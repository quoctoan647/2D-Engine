using System.Numerics;
using Engine2D.Core;
using Engine2D.Runtime;

namespace Workshop;

/// <summary>Validated scene catalog changes backed by the project manifest.</summary>
internal static class SceneCatalog
{
    public static Engine2DWorkspace Rename(Engine2DWorkspace workspace, string id, string name)
    {
        var draft = new ProjectDraft(workspace);
        Engine2DSceneEntry entry = Find(draft.Settings, id);
        entry.Name = Required(name, "Enter a scene display name.");
        return draft.Save();
    }

    public static Engine2DWorkspace SetStartup(Engine2DWorkspace workspace, string id)
    {
        _ = Find(workspace, id);
        var draft = new ProjectDraft(workspace);
        draft.Settings.StartupScene = id;
        return draft.Save();
    }

    public static Engine2DWorkspace RegisterExisting(Engine2DWorkspace workspace, string id, string name, string path)
    {
        string relative = NormalizeScenePath(path);
        string absolute = workspace.ResolveProjectPath(relative);
        if (!File.Exists(absolute)) throw new FileNotFoundException("Choose an existing scene file under Scenes.", absolute);
        Scene2D.Load(absolute);
        var draft = new ProjectDraft(workspace);
        EnsureUnused(draft.Settings, id, relative);
        draft.Settings.Scenes.Add(new() { Id = RequiredId(id), Name = Required(name, "Enter a scene display name."), Path = relative });
        return draft.Save();
    }

    public static Engine2DWorkspace Create(Engine2DWorkspace workspace, string id, string name)
    {
        id = RequiredId(id);
        name = Required(name, "Enter a scene display name.");
        string relative = $"Scenes/{id}.scene.json";
        var draft = new ProjectDraft(workspace);
        EnsureUnused(draft.Settings, id, relative);
        var window = workspace.Settings.Window;
        var scene = new Scene2D { Name = name, Size = new Vector2(window.Width, window.Height) };
        scene.Entities.Add(new Entity2D
        {
            Id = "main-camera",
            Name = "Main Camera",
            LocalPosition = scene.Size / 2,
            Size = Vector2.One,
            Camera = new Camera2D()
        });
        scene.ActiveCameraEntityId = "main-camera";
        draft.Settings.Scenes.Add(new() { Id = id, Name = name, Path = relative });
        return draft.Save(new Dictionary<string, byte[]> { [relative] = Serialize(scene) });
    }

    public static Engine2DWorkspace Duplicate(Engine2DWorkspace workspace, string sourceId, string id, string name)
    {
        Engine2DSceneEntry source = Find(workspace, sourceId);
        id = RequiredId(id);
        name = Required(name, "Enter a scene display name.");
        string relative = $"Scenes/{id}.scene.json";
        var draft = new ProjectDraft(workspace);
        EnsureUnused(draft.Settings, id, relative);
        string sourcePath = workspace.GetScenePath(source.Id);
        Scene2D scene = Scene2D.Load(sourcePath);
        scene.Name = name;
        draft.Settings.Scenes.Add(new() { Id = id, Name = name, Path = relative });
        return draft.Save(new Dictionary<string, byte[]> { [relative] = Serialize(scene) });
    }

    public static Engine2DWorkspace Relocate(Engine2DWorkspace workspace, string id, string path)
    {
        var draft = new ProjectDraft(workspace);
        Engine2DSceneEntry entry = Find(draft.Settings, id);
        string relative = NormalizeScenePath(path);
        string source = workspace.GetScenePath(id);
        string sourceRelative = entry.Path;
        string destination = workspace.ResolveProjectPath(relative);
        if (string.Equals(source, destination, StringComparison.OrdinalIgnoreCase)) return workspace;
        if (!File.Exists(source)) throw new FileNotFoundException("The registered scene file is missing.", source);
        if (File.Exists(destination)) throw new IOException("The destination already exists.");
        if (draft.Settings.Scenes.Any(s => s.Id != id && string.Equals(s.Path, relative, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Another scene already uses that path.");
        byte[] content = File.ReadAllBytes(source);
        entry.Path = relative;
        Engine2DWorkspace saved = draft.Save(new Dictionary<string, byte[]> { [relative] = content });
        try
        {
            if (!File.Exists(source) || !File.ReadAllBytes(source).AsSpan().SequenceEqual(content))
                throw new IOException("The source scene changed while it was being moved.");
            File.Delete(source);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            try
            {
                var rollback = new ProjectDraft(saved);
                Find(rollback.Settings, id).Path = sourceRelative;
                _ = rollback.Save();
                if (File.Exists(destination))
                {
                    if (!File.ReadAllBytes(destination).AsSpan().SequenceEqual(content))
                        throw new IOException("The new scene file changed before rollback and has been preserved.");
                    File.Delete(destination);
                }
            }
            catch (Exception rollbackError) when (rollbackError is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException)
            {
                throw new IOException($"Could not finish moving the scene. The original file remains at '{source}' and the new file remains registered at '{relative}'. Project rollback also failed: {rollbackError.Message}", error);
            }
            throw new IOException($"Could not move scene file. The catalog was restored and the original remains at '{source}'.", error);
        }
        return saved;
    }

    public static Engine2DWorkspace Remove(Engine2DWorkspace workspace, string id)
    {
        var draft = new ProjectDraft(workspace);
        if (draft.Settings.Scenes.Count <= 1) throw new InvalidOperationException("A project must keep at least one scene.");
        Engine2DSceneEntry entry = Find(draft.Settings, id);
        if (string.Equals(draft.Settings.StartupScene, id, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Choose another startup scene before removing this scene.");
        draft.Settings.Scenes.Remove(entry);
        return draft.Save();
    }

    private static Engine2DSceneEntry Find(Engine2DWorkspace workspace, string id) => Find(workspace.Settings, id);

    private static Engine2DSceneEntry Find(Engine2DProjectSettings settings, string id) =>
        settings.Scenes.SingleOrDefault(scene => string.Equals(scene.Id, id, StringComparison.OrdinalIgnoreCase))
        ?? throw new InvalidOperationException($"Scene ID '{id}' is not registered in this project.");

    private static void EnsureUnused(Engine2DProjectSettings settings, string id, string path)
    {
        id = RequiredId(id);
        if (settings.Scenes.Any(scene => string.Equals(scene.Id, id, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Scene ID '{id}' is already in use.");
        if (settings.Scenes.Any(scene => string.Equals(scene.Path, path, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Scene path '{path}' is already registered.");
    }

    private static string RequiredId(string id)
    {
        id = Required(id, "Enter a stable scene ID.");
        if (id.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.')) || !char.IsAsciiLetter(id[0]))
            throw new ArgumentException("Scene IDs must start with a letter and contain only letters, numbers, '.', '_' or '-'.");
        return id;
    }

    private static string NormalizeScenePath(string path)
    {
        path = Required(path, "Choose a scene path.");
        path = path.Replace('\\', '/');
        if (Path.IsPathRooted(path) || path.Split('/').Any(part => part is "" or "." or "..") ||
            !path.StartsWith("Scenes/", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(Path.GetExtension(path), ".json", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Scene files must use a project-relative JSON path under Scenes/.");
        return path;
    }

    private static string Required(string value, string message) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException(message) : value.Trim();

    private static byte[] Serialize(Scene2D scene)
    {
        string temporary = Path.Combine(Path.GetTempPath(), "engine2d-scene-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            scene.Save(temporary);
            return File.ReadAllBytes(temporary);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }
}
