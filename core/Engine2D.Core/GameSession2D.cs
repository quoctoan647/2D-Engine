using System.Numerics;

namespace Engine2D.Core;

public sealed class GameSession2D : IDisposable
{
    private Scene2D _authoredScene;
    private readonly ScriptRegistry _registry;
    private ISceneScript? _sceneScript;
    private bool _entered;
    private readonly Dictionary<string, ScriptInstance> _scripts = new(StringComparer.Ordinal);
    private readonly int _maxCatchUpSteps;
    private string? _nextSceneId;
    private readonly int _ownerThread = Environment.CurrentManagedThreadId;
    private InputActionTracker2D _actions;
    private Box2DWorld2D _physics;
    private InputSnapshot _input = new();
    private readonly HashSet<GameKey2D> _pendingPressed = [];
    private readonly HashSet<GameKey2D> _pendingReleased = [];
    private readonly HashSet<int> _pendingVirtualPressed = [];
    private readonly HashSet<int> _pendingVirtualReleased = [];
    private PointerButton2D _pendingButtonsPressed;
    private PointerButton2D _pendingButtonsReleased;
    private float _accumulator;
    private bool _resetRequested;
    private bool _disposed;

    public Scene2D RuntimeScene { get; private set; }
    public string? StatusText { get; private set; }
    public float FixedStepSeconds => _authoredScene.Physics.FixedStepSeconds;
    public Func<string, Scene2D>? SceneLoader { private get; init; }
    public double DroppedTimeSeconds { get; private set; }

    public GameSession2D(Scene2D authoredScene, IReadOnlyDictionary<string, Func<IGameScript>> scriptFactories, int maxCatchUpSteps = 8)
        : this(authoredScene, scriptFactories, InputActionMap2D.Empty, maxCatchUpSteps) { }

    public GameSession2D(Scene2D authoredScene, IReadOnlyDictionary<string, Func<IGameScript>> scriptFactories,
        InputActionMap2D inputActions, int maxCatchUpSteps = 8)
        : this(authoredScene, new ScriptRegistry(scriptFactories), inputActions, maxCatchUpSteps) { }

    public GameSession2D(Scene2D authoredScene, ScriptRegistry registry)
        : this(authoredScene, registry, InputActionMap2D.Empty) { }

    public GameSession2D(Scene2D authoredScene, ScriptRegistry registry,
        InputActionMap2D inputActions, int maxCatchUpSteps = 8)
    {
        ArgumentNullException.ThrowIfNull(authoredScene);
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(inputActions);
        if (maxCatchUpSteps is < 1 or > 120) throw new ArgumentOutOfRangeException(nameof(maxCatchUpSteps));
        IReadOnlyList<string> errors = authoredScene.Validate();
        if (errors.Count != 0) throw new InvalidDataException("Cannot start invalid scene:\n- " + string.Join("\n- ", errors));
        _authoredScene = authoredScene.DeepClone();
        _registry = registry;
        _actions = new InputActionTracker2D(inputActions);
        _maxCatchUpSteps = maxCatchUpSteps;
        RuntimeScene = _authoredScene.DeepClone();
        _physics = CreatePhysics(RuntimeScene);
        try
        {
            PrepareScriptInstances();
            _physics.Step(RuntimeScene, 0);
            SyncCameraFollow();
        }
        catch
        {
            _physics.Dispose();
            throw;
        }
    }

    /// <summary>Discard fractional wall time and advance the paused simulation by one fixed tick.</summary>
    public void StepOnce(InputSnapshot input)
    {
        VerifyUsable();
        ArgumentNullException.ThrowIfNull(input);
        _accumulator = 0;
        Advance(FixedStepSeconds, input);
    }

    public void Advance(float elapsedSeconds, InputSnapshot input)
    {
        VerifyUsable();
        ArgumentNullException.ThrowIfNull(input);
        if (!float.IsFinite(elapsedSeconds) || elapsedSeconds < 0) throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));
        BufferKeyEdges(_input.KeysDown, input.KeysDown, input.KeysPressed, input.KeysReleased,
            _pendingPressed, _pendingReleased);
        BufferKeyEdges(_input.VirtualKeysDown, input.VirtualKeysDown, input.VirtualKeysPressed, input.VirtualKeysReleased,
            _pendingVirtualPressed, _pendingVirtualReleased);
        PointerSnapshot2D pointer = input.Pointer;
        PointerButton2D previousButtons = _input.Pointer.ButtonsDown;
        _pendingButtonsPressed |= pointer.ButtonsPressed | (pointer.ButtonsDown & ~previousButtons);
        _pendingButtonsReleased |= pointer.ButtonsReleased | (previousButtons & ~pointer.ButtonsDown);
        _actions.Observe(input);
        _input = input.WithEdges(_pendingPressed, _pendingReleased, _pendingVirtualPressed, _pendingVirtualReleased,
            _pendingButtonsPressed, _pendingButtonsReleased, _actions.Snapshot());
        float acceptedTime = MathF.Min(elapsedSeconds, FixedStepSeconds * _maxCatchUpSteps);
        DroppedTimeSeconds += elapsedSeconds - acceptedTime;
        _accumulator += acceptedTime;
        int steps = 0;
        while (_accumulator >= FixedStepSeconds && steps < _maxCatchUpSteps)
        {
            _accumulator -= FixedStepSeconds;
            try { RunFixedStep(); }
            catch
            {
                try { Dispose(); } catch { }
                throw;
            }
            steps++;
            ClearInputEdges();
            _input = _input.WithoutEdges(_actions.Snapshot());
        }
        if (_accumulator >= FixedStepSeconds)
        {
            float kept = _accumulator % FixedStepSeconds;
            DroppedTimeSeconds += _accumulator - kept;
            _accumulator = kept;
        }
    }

    /// <summary>Replaces action bindings for subsequent updates, using the currently held controls as the baseline.</summary>
    public void SetInputActionMap(InputActionMap2D map)
    {
        VerifyUsable();
        ArgumentNullException.ThrowIfNull(map);
        _actions = new InputActionTracker2D(map);
        _actions.Observe(_input.WithoutEdges());
        _actions.ClearEdges();
    }

    /// <summary>Adds or replaces one action without changing other bindings or their pending transitions.</summary>
    public void RebindInputAction(string name, InputActionBinding2D controls)
    {
        VerifyUsable();
        _actions = _actions.Rebind(name, controls, _input);
    }

    public void Reset()
    {
        VerifyUsable();
        ResetCore();
    }

    private void ResetCore(bool preserveHeldInput = false, Scene2D? nextScene = null)
    {
        _resetRequested = false;
        try { StopScripts(); }
        catch
        {
            _physics.Dispose();
            _disposed = true;
            throw;
        }
        _physics.Dispose();
        _nextSceneId = null;
        StatusText = null;
        if (nextScene is not null) _authoredScene = nextScene.DeepClone();
        RuntimeScene = _authoredScene.DeepClone();
        _physics = CreatePhysics(RuntimeScene);
        try
        {
            PrepareScriptInstances();
            _physics.Step(RuntimeScene, 0);
            SyncCameraFollow();
        }
        catch
        {
            _physics.Dispose();
            _disposed = true;
            throw;
        }
        _resetRequested = false;
        _accumulator = 0;
        DroppedTimeSeconds = 0;
        if (!preserveHeldInput)
        {
            _input = new InputSnapshot();
            _actions.Reset();
        }
        ClearInputEdges();
    }

    public void Dispose()
    {
        if (_disposed) return;
        VerifyOwnerThread();
        try { StopScripts(); }
        finally
        {
            _physics.Dispose();
            _disposed = true;
        }
    }

    private void RunFixedStep()
    {
        if (_sceneScript != null)
        {
            var context = new SceneContext(this, _input, FixedStepSeconds);
            if (!_entered)
            {
                _sceneScript.OnEnter(context);
                _entered = true;
            }
            _sceneScript.OnUpdate(context, FixedStepSeconds);
        }
        SynchronizeScripts();
        foreach (Entity2D entity in RuntimeScene.Entities.ToArray())
        {
            if (!entity.Enabled || !ReferenceEquals(Find(entity.Id), entity) || !_scripts.TryGetValue(entity.Id, out ScriptInstance? instance)) continue;
            GameContext context = new(this, entity, _input, FixedStepSeconds);
            if (!instance.Started)
            {
                instance.Script.OnStart(context);
                instance.Started = true;
            }
            instance.Script.OnUpdate(context, FixedStepSeconds);
        }
        if (_nextSceneId is not null)
        {
            Scene2D next = SceneLoader!(_nextSceneId);
            IReadOnlyList<string> errors = next.Validate();
            if (errors.Count != 0) throw new InvalidDataException("Cannot start invalid scene:\n- " + string.Join("\n- ", errors));
            ResetCore(preserveHeldInput: true, nextScene: next);
            return;
        }
        if (_resetRequested)
        {
            ResetCore(preserveHeldInput: true);
            return;
        }
        _physics.Step(RuntimeScene, FixedStepSeconds);
        SyncCameraFollow();
    }

    private void ClearInputEdges()
    {
        _pendingPressed.Clear();
        _pendingReleased.Clear();
        _pendingVirtualPressed.Clear();
        _pendingVirtualReleased.Clear();
        _pendingButtonsPressed = PointerButton2D.None;
        _pendingButtonsReleased = PointerButton2D.None;
        _actions.ClearEdges();
    }

    private static void BufferKeyEdges<TKey>(IReadOnlySet<TKey> previous, IReadOnlySet<TKey> current,
        IReadOnlySet<TKey> pressed, IReadOnlySet<TKey> released, HashSet<TKey> pendingPressed, HashSet<TKey> pendingReleased)
    {
        pendingPressed.UnionWith(pressed);
        pendingReleased.UnionWith(released);
        foreach (TKey key in current)
            if (!previous.Contains(key)) pendingPressed.Add(key);
        foreach (TKey key in previous)
            if (!current.Contains(key)) pendingReleased.Add(key);
    }

    private void SynchronizeScripts()
    {
        foreach (string stale in _scripts.Keys.Where(id => RuntimeScene.Entities.All(entity => entity.Id != id || !entity.Enabled || entity.Script is null)).ToArray())
            StopScript(stale);
        foreach (Entity2D entity in RuntimeScene.Entities)
        {
            if (!entity.Enabled || entity.Script is not { } attachment) continue;
            if (_scripts.TryGetValue(entity.Id, out ScriptInstance? current) && current.TypeId == attachment.TypeId) continue;
            StopScript(entity.Id);
            _scripts.Add(entity.Id, CreateEntityScript(attachment));
        }
    }

    private void PrepareScriptInstances()
    {
        if (RuntimeScene.Script is { } binding)
        {
            if (!_registry.SceneFactories.TryGetValue(binding.TypeId, out var factory))
                throw new InvalidOperationException($"No scene script is registered for type ID '{binding.TypeId}'.");
            _sceneScript = factory();
            ScriptPropertyBinder.Apply(_sceneScript, binding.Properties);
        }
        foreach (Entity2D entity in RuntimeScene.Entities)
            if (entity.Script is { } attachment)
                _scripts.Add(entity.Id, CreateEntityScript(attachment));
    }

    private ScriptInstance CreateEntityScript(ScriptComponent attachment)
    {
        if (!_registry.Factories.TryGetValue(attachment.TypeId, out var factory))
            throw new InvalidOperationException($"No game script is registered for type ID '{attachment.TypeId}'.");
        IGameScript script = factory() ?? throw new InvalidOperationException($"Factory for '{attachment.TypeId}' returned null.");
        ScriptPropertyBinder.Apply(script, attachment.Properties);
        return new ScriptInstance(attachment.TypeId, script);
    }

    private void StopScripts()
    {
        List<Exception> failures = [];
        foreach (string id in _scripts.Keys.ToArray())
        {
            try { StopScript(id); }
            catch (Exception exception) { failures.Add(exception); }
        }
        if (_entered)
        {
            try { _sceneScript!.OnExit(new SceneContext(this, _input, FixedStepSeconds)); }
            catch (Exception exception) { failures.Add(exception); }
        }
        _entered = false;
        _sceneScript = null;
        if (failures.Count != 0) throw new AggregateException("One or more game scripts failed while stopping.", failures);
    }

    private void StopScript(string id)
    {
        if (!_scripts.Remove(id, out ScriptInstance? instance) || !instance.Started) return;
        Entity2D? entity = Find(id);
        if (entity is not null) instance.Script.OnStop(new GameContext(this, entity, _input, FixedStepSeconds));
    }

    private void SyncCameraFollow()
    {
        foreach (Entity2D cameraEntity in RuntimeScene.Entities)
        {
            if (cameraEntity.Camera?.FollowEntityId is not { Length: > 0 } targetId) continue;
            Entity2D? target = Find(targetId);
            if (target is not null) cameraEntity.Position = target.Position + cameraEntity.Camera.FollowOffset;
        }
    }

    internal Entity2D? Find(string id) => RuntimeScene.Entities.FirstOrDefault(entity => entity.Id == id);
    internal void CreateEntity(Entity2D entity)
    {
        if (Find(entity.Id) is not null) throw new InvalidOperationException($"Entity ID '{entity.Id}' already exists.");
        RuntimeScene.Entities.Add(entity);
    }
    internal void DestroyEntity(string id)
    {
        try { StopScript(id); }
        finally
        {
            foreach (var child in RuntimeScene.Entities.Where(e => e.ParentId == id))
                RuntimeScene.Reparent(child, null);
            RuntimeScene.Entities.RemoveAll(entity => entity.Id == id);
        }
    }
    internal void ApplyForce(string id, Vector2 force) => _physics.ApplyForce(id, force);
    internal void ApplyImpulse(string id, Vector2 impulse) => _physics.ApplyImpulse(id, impulse);
    internal IReadOnlyList<PhysicsContact2D> GetContacts(string id) => _physics.GetContacts(id);
    internal IReadOnlyList<string> GetTriggerOverlaps(string id) => _physics.GetTriggerOverlaps(id);
    internal void Teleport(string id, Vector2 position, float rotationRadians)
    {
        if (!SceneMath.IsFinite(position) || !float.IsFinite(rotationRadians)) throw new ArgumentOutOfRangeException(nameof(position));
        Entity2D entity = Find(id) ?? throw new KeyNotFoundException($"Entity '{id}' does not exist.");
        entity.Position = position;
        entity.RotationRadians = rotationRadians;
        _physics.SetTransform(id, position, rotationRadians);
    }
    internal void SetStatusText(string? text)
    {
        VerifyUsable();
        StatusText = string.IsNullOrWhiteSpace(text) ? null : text.ReplaceLineEndings(" ");
    }
    internal void RequestReset() => _resetRequested = true;
    internal void RequestScene(string sceneId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sceneId);
        if (SceneLoader is null) throw new InvalidOperationException("This session has no scene loader.");
        _nextSceneId ??= sceneId;
    }
    internal IReadOnlyList<Entity2D> Overlaps(string? excludeEntityId)
    {
        List<Entity2D> result = [];
        Entity2D[] candidates = RuntimeScene.Entities.Where(entity => entity.Enabled && entity.Id != excludeEntityId &&
            (entity.BoxCollider is not null || entity.CircleCollider is not null)).ToArray();
        Entity2D? source = excludeEntityId is null ? null : Find(excludeEntityId);
        if (source is null || source.BoxCollider is null && source.CircleCollider is null) return result;
        foreach (Entity2D candidate in candidates)
            if (Intersects(source, candidate)) result.Add(candidate);
        return result;
    }
    internal void SetCameraFollow(string cameraId, string? targetId)
    {
        Entity2D? entity = Find(cameraId);
        if (entity?.Camera is null) throw new InvalidOperationException($"'{cameraId}' is not a camera entity.");
        if (targetId is not null && Find(targetId) is null) throw new KeyNotFoundException($"Entity '{targetId}' does not exist.");
        for (var target = targetId is null ? null : Find(targetId); target != null; target = target.Parent)
            if (target == entity) throw new InvalidOperationException("A camera cannot follow itself or its descendants.");
        entity.Camera.FollowEntityId = targetId;
    }

    private static bool Intersects(Entity2D left, Entity2D right)
    {
        static Vector2 Center(Entity2D e) =>
            e.Position + Vector2.Transform(e.ColliderOffset, Matrix3x2.CreateRotation(e.RotationRadians));
        Vector2 a = Center(left), b = Center(right);
        bool leftCircle = left.CircleCollider is not null, rightCircle = right.CircleCollider is not null;
        if (leftCircle && rightCircle)
        {
            float sum = left.CircleRadius + right.CircleRadius;
            return Vector2.DistanceSquared(a, b) <= sum * sum;
        }
        if (!leftCircle && !rightCircle)
        {
            // Test the two local axes of each oriented box.
            static bool OnAxes(Entity2D box, Entity2D other, Vector2 delta)
            {
                var distance = Vector2.Abs(Vector2.Transform(delta, Matrix3x2.CreateRotation(-box.RotationRadians)));
                float angle = other.RotationRadians - box.RotationRadians;
                var size = other.BoxSize;
                var extent = box.BoxSize + MathF.Abs(MathF.Cos(angle)) * size +
                    MathF.Abs(MathF.Sin(angle)) * new Vector2(size.Y, size.X);
                return distance.X * 2 <= extent.X && distance.Y * 2 <= extent.Y;
            }
            return OnAxes(left, right, b - a) && OnAxes(right, left, a - b);
        }
        Entity2D circle = leftCircle ? left : right;
        Entity2D box = leftCircle ? right : left;
        Vector2 circleCenter = leftCircle ? a : b, boxCenter = leftCircle ? b : a;
        var point = Vector2.Transform(circleCenter - boxCenter, Matrix3x2.CreateRotation(-box.RotationRadians));
        var half = box.BoxSize * .5f;
        return Vector2.DistanceSquared(point, Vector2.Clamp(point, -half, half)) <= circle.CircleRadius * circle.CircleRadius;
    }

    private static Box2DWorld2D CreatePhysics(Scene2D scene) =>
        new(scene.Physics.Gravity, scene.Physics.PixelsPerMeter, scene.Physics.Substeps);
    private void VerifyUsable()
    {
        VerifyOwnerThread();
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
    private void VerifyOwnerThread()
    {
        if (Environment.CurrentManagedThreadId != _ownerThread)
            throw new InvalidOperationException("GameSession2D must only be advanced and disposed on its creating thread.");
    }
    private sealed class ScriptInstance(string typeId, IGameScript script)
    {
        public string TypeId { get; } = typeId;
        public IGameScript Script { get; } = script;
        public bool Started { get; set; }
    }
}

public class SceneContext
{
    private protected readonly GameSession2D _session;
    public Scene2D Scene => _session.RuntimeScene;
    public InputSnapshot Input { get; }
    public float DeltaTime { get; }

    internal SceneContext(GameSession2D session, InputSnapshot input, float deltaTime)
    { _session = session; Input = input; DeltaTime = deltaTime; }

    public Entity2D? Find(string id) => _session.Find(id);
    public Entity2D CreateEntity(string name)
    {
        Entity2D entity = new() { Name = string.IsNullOrWhiteSpace(name) ? "Entity" : name };
        _session.CreateEntity(entity);
        return entity;
    }
    public void DestroyEntity(string id) => _session.DestroyEntity(id);
    /// <summary>Show a single line until replaced, cleared with null, or the scene restarts or changes.</summary>
    public void SetStatusText(string? text) => _session.SetStatusText(text);
    /// <summary>Restarts from the authored scene after the current script-update phase finishes.</summary>
    public void RequestRestart() => _session.RequestReset();
    /// <summary>Loads a project scene by manifest ID after script updates. The first scene request wins over restarts.</summary>
    public void RequestScene(string sceneId) => _session.RequestScene(sceneId);
    /// <summary>Replaces the session's action bindings for subsequent updates.</summary>
    public void SetInputActionMap(InputActionMap2D map) => _session.SetInputActionMap(map);
    /// <summary>Adds or replaces the bindings for one action for subsequent updates.</summary>
    public void RebindInputAction(string name, InputActionBinding2D controls) => _session.RebindInputAction(name, controls);
    public void SetCameraFollow(string cameraEntityId, string? targetEntityId) => _session.SetCameraFollow(cameraEntityId, targetEntityId);
}

public sealed class GameContext : SceneContext
{
    public Entity2D Entity { get; }

    internal GameContext(GameSession2D session, Entity2D entity, InputSnapshot input, float deltaTime)
        : base(session, input, deltaTime) => Entity = entity;

    public void ApplyForce(Vector2 force) => _session.ApplyForce(Entity.Id, force);
    public void ApplyImpulse(Vector2 impulse) => _session.ApplyImpulse(Entity.Id, impulse);
    /// <summary>Returns the current Box2D contact manifold data for this body's solid fixture.</summary>
    public IReadOnlyList<PhysicsContact2D> GetContacts() => _session.GetContacts(Entity.Id);
    /// <summary>Returns exact current overlaps for this entity when its collider is a trigger.</summary>
    public IReadOnlyList<string> GetTriggerOverlaps() => _session.GetTriggerOverlaps(Entity.Id);
    public void Teleport(Vector2 position, float rotationRadians = 0) => _session.Teleport(Entity.Id, position, rotationRadians);
    public IReadOnlyList<Entity2D> Overlaps(string? excludeEntityId = null) => _session.Overlaps(excludeEntityId ?? Entity.Id);
}
