using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Numerics;

namespace Engine2D.Core;

/// <summary>A reusable scene route with pointer and input action support.</summary>
[GameScript("engine2d.scene-button")]
public sealed class SceneButton : IGameScript
{
    private static readonly ConditionalWeakTable<Scene2D, MenuState> States = new();
    private Vector4 baseTint = Vector4.One;

    [SceneProperty(DisplayName = "Target scene", Description = "Scene opened when this button is activated.", ReferenceKind = ScenePropertyReferenceKind.Scene)]
    public string TargetSceneId { get; set; } = "";

    [SceneProperty(DisplayName = "Input action", Description = "Optional action that activates this button.", ReferenceKind = ScenePropertyReferenceKind.InputAction)]
    public string InputActionName { get; set; } = "";

    [SceneProperty(DisplayName = "Navigation order", Description = "Order used by the menu's up and down actions.", Min = 0, Max = 999)]
    public int NavigationOrder { get; set; }

    [SceneProperty(DisplayName = "Selection marker", Description = "Optional entity moved over the selected button.", ReferenceKind = ScenePropertyReferenceKind.Entity)]
    public string SelectionEntityId { get; set; } = "";

    [SceneProperty(DisplayName = "Hover tint", Description = "RGBA multiplier for a hovered button.")]
    public Vector4 HoverTint { get; set; } = new(0.78f, 0.9f, 1, 1);

    [SceneProperty(DisplayName = "Selected tint", Description = "RGBA multiplier for keyboard focus.")]
    public Vector4 SelectedTint { get; set; } = new(0.45f, 0.82f, 1, 1);

    public void OnStart(GameContext context)
    {
        baseTint = context.Entity.Sprite?.Tint ?? Vector4.One;
        MenuState state = States.GetValue(context.Scene, static _ => new MenuState());
        state.EnsureSelection(context.Scene);
        state.MoveMarker(context.Scene, SelectionEntityId);
    }

    public void OnUpdate(GameContext context, float deltaTime)
    {
        if (string.IsNullOrWhiteSpace(TargetSceneId) || context.Entity.Sprite is null || baseTint.W <= 0) return;

        MenuState state = States.GetValue(context.Scene, static _ => new MenuState());
        state.EnsureSelection(context.Scene);
        state.Observe(context.Scene, context.Input);

        Entity2D entity = context.Entity;
        bool hovered = state.HoveredEntityId == entity.Id;

        bool actionPressed = !string.IsNullOrEmpty(InputActionName) && context.Input.WasActionPressed(InputActionName);
        bool activated = actionPressed || hovered && context.Input.Pointer.WasPressed(PointerButton2D.Left);
        if (activated)
        {
            state.SelectedEntityId = entity.Id;
            context.RequestScene(TargetSceneId);
            return;
        }

        if (context.Input.WasActionPressed("confirm") && state.SelectedEntityId == entity.Id)
        {
            context.RequestScene(TargetSceneId);
            return;
        }

        state.MoveMarker(context.Scene, SelectionEntityId);
        if (entity.Sprite is { } sprite)
            sprite.Tint = baseTint * Vector4.Clamp(hovered ? HoverTint :
                state.SelectedEntityId == entity.Id ? SelectedTint : Vector4.One, Vector4.Zero, Vector4.One);
    }

    private static bool Contains(Entity2D entity, Vector2? worldPoint)
    {
        if (worldPoint is not Vector2 point || !entity.Enabled || entity.WorldScale <= 0) return false;
        Vector2 local = entity.InverseTransformPoint(point);
        return MathF.Abs(local.X) <= entity.Size.X / 2 && MathF.Abs(local.Y) <= entity.Size.Y / 2;
    }

    private sealed class MenuState
    {
        public string? SelectedEntityId { get; set; }
        public Vector2? LastPointer { get; private set; }
        private InputSnapshot? lastInput;
        public bool PointerMoved { get; private set; }
        public string? HoveredEntityId { get; private set; }

        public void Observe(Scene2D scene, InputSnapshot input)
        {
            if (ReferenceEquals(lastInput, input)) return;
            lastInput = input;
            PointerMoved = input.Pointer.WorldPosition != LastPointer;
            LastPointer = input.Pointer.WorldPosition;
            EnsureSelection(scene);
            HoveredEntityId = scene.Entities.Select((entity, index) => (entity, index))
                .Where(item => item.entity.Sprite is not null && item.entity.Enabled && IsButton(item.entity) &&
                    Contains(item.entity, input.Pointer.WorldPosition))
                .OrderByDescending(item => item.entity.Sprite!.Layer)
                .ThenByDescending(item => item.index)
                .Select(item => item.entity.Id)
                .FirstOrDefault();
            if (PointerMoved && HoveredEntityId is not null) SelectedEntityId = HoveredEntityId;
            if (input.WasActionPressed("up")) MoveSelection(scene, -1);
            if (input.WasActionPressed("down")) MoveSelection(scene, 1);
        }

        public void EnsureSelection(Scene2D scene)
        {
            if (SelectedEntityId is not null && scene.Entities.Any(entity => entity.Enabled && entity.Id == SelectedEntityId && IsButton(entity))) return;
            SelectedEntityId = Buttons(scene).FirstOrDefault()?.Id;
        }

        public void MoveSelection(Scene2D scene, int direction)
        {
            Entity2D[] buttons = Buttons(scene).ToArray();
            if (buttons.Length == 0) return;
            int current = Array.FindIndex(buttons, entity => entity.Id == SelectedEntityId);
            if (current < 0) current = 0;
            SelectedEntityId = buttons[(current + direction + buttons.Length) % buttons.Length].Id;
        }

        public void MoveMarker(Scene2D scene, string markerId)
        {
            if (string.IsNullOrWhiteSpace(markerId)) return;
            Entity2D? marker = scene.Entities.FirstOrDefault(entity => entity.Id == markerId);
            Entity2D? selected = scene.Entities.FirstOrDefault(entity => entity.Id == SelectedEntityId);
            if (marker is not null && selected is not null) marker.Position = selected.Position;
        }

        private static IEnumerable<Entity2D> Buttons(Scene2D scene) => scene.Entities
            .Where(entity => entity.Enabled && IsButton(entity))
            .OrderBy(entity => ReadInt(entity, "navigationOrder"))
            .ThenBy(entity => entity.Id, StringComparer.Ordinal);

        private static bool IsButton(Entity2D entity) => entity.Script?.TypeId == "engine2d.scene-button" && entity.Sprite is { Tint.W: > 0 };

        private static int ReadInt(Entity2D entity, string name) =>
            entity.Script?.Properties.TryGetValue(name, out JsonElement value) == true && value.TryGetInt32(out int number) ? number : 0;
    }
}
