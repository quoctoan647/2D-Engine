using System.Text.Json.Nodes;
using System.Text.Json;
using Engine2D.Core;
using Engine2D.Runtime;

namespace Workshop;

public sealed record AssetRecord(string RelativePath, bool IsImage, bool Exists);
public sealed record AssetReference(string SceneId, string ScenePath, string OwnerId,
    string OwnerName, string AssetPath, bool InDirtyDocument);
public sealed record AssetOperationPreview(string SourcePath, string DestinationPath,
    IReadOnlyList<AssetReference> References, IReadOnlyList<string> Warnings)
{
    public IReadOnlyList<string> AffectedScenes => References.Select(item => item.ScenePath)
        .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
}
public sealed record AssetRootPreview(string CurrentRoot, string DestinationRoot, int FileCount,
    IReadOnlyList<AssetReference> References, IReadOnlyList<string> Warnings);
public enum RepairKind { MissingScene, MissingAsset }
public sealed record ProjectRepair(RepairKind Kind, string SceneId, string ScenePath,
    string? EntityId, string MissingPath, string Message);

/// <summary>Indexes project assets and updates their scene references through Workshop.</summary>
public sealed class AssetLibrary
{
    private readonly EditorSession session;
    private readonly Engine2DWorkspace workspace;
    private readonly string root;

    public string AssetRoot => workspace.AssetRootPath;

    public AssetLibrary(EditorSession current)
    {
        session = current ?? throw new ArgumentNullException(nameof(current));
        workspace = current.Workspace;
        root = Path.GetFullPath(workspace.AssetRootPath);
        EnsureNoLinks(root);
    }

    public IReadOnlyList<AssetRecord> ListAssets(string? folder = null, string? search = null)
    {
        string directory = folder is null ? root : AssetPath(folder, allowMissing: false);
        if (!Directory.Exists(directory)) return [];
        EnsureNoLinks(directory);
        string query = search?.Trim() ?? string.Empty;
        List<AssetRecord> result = [];
        var pending = new Stack<string>();
        pending.Push(directory);
        while (pending.TryPop(out string? current))
        {
            foreach (string path in Directory.EnumerateFileSystemEntries(current))
            {
                EnsureNoLinks(path);
                if (Directory.Exists(path)) { pending.Push(path); continue; }
                string relative = Relative(path);
                bool image = string.Equals(Path.GetExtension(path), ".png", StringComparison.OrdinalIgnoreCase);
                if (!image || !relative.Contains(query, StringComparison.OrdinalIgnoreCase)) continue;
                result.Add(new(relative, image, true));
            }
        }
        return result.OrderBy(item => item.RelativePath, StringComparer.OrdinalIgnoreCase).ToArray();
    }

    public IReadOnlyList<AssetReference> FindReferences(string relativeAssetPath) =>
        References().Where(item => Same(item.AssetPath, Normalize(relativeAssetPath))).ToList();

    public ILookup<string, AssetReference> ReferenceIndex() =>
        References().ToLookup(item => Normalize(item.AssetPath), StringComparer.OrdinalIgnoreCase);

    private IEnumerable<AssetReference> References()
    {
        foreach (Engine2DSceneEntry entry in workspace.Settings.Scenes)
        {
            string scenePath = workspace.GetScenePath(entry.Id);
            Scene2D scene;
            bool dirty = session.Dirty && string.Equals(entry.Id, session.CurrentSceneId, StringComparison.OrdinalIgnoreCase);
            try { scene = dirty ? session.Scene : Scene2D.Load(scenePath); }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            { throw new InvalidDataException($"Cannot safely index scene '{entry.Id}' at '{scenePath}'. Repair it before changing assets.", error); }
            foreach (Entity2D entity in scene.Entities)
                if (entity.Sprite is { AssetPath.Length: > 0 } sprite)
                    yield return new(entry.Id, scenePath, entity.Id, entity.Name, sprite.AssetPath, dirty);
        }
    }

    public string CreateFolder(string? parent, string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            name.EndsWith('.') || name.EndsWith(' ')) throw new ArgumentException("Enter a valid folder name.");
        string folder = Normalize((parent ?? workspace.Settings.AssetRoot) + "/" + name);
        string target = AssetPath(folder, true);
        if (Directory.Exists(target) || File.Exists(target)) throw new IOException("That name is already in use.");
        Directory.CreateDirectory(target);
        return folder;
    }

    public string Import(string? folder, string source)
    {
        ValidatePng(source);
        string relative = Normalize((folder ?? workspace.Settings.AssetRoot) + "/" + Path.GetFileName(source));
        string target = AssetPath(relative, true);
        if (File.Exists(target)) throw new IOException("This file already exists. Select it or use Replace PNG.");
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(source, target, overwrite: false);
        return relative;
    }

    public AssetOperationPreview PreviewMove(string sourcePath, string destinationPath)
    {
        string source = Normalize(sourcePath);
        string destination = Normalize(destinationPath);
        if (!destination.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Keep the .png extension when renaming an image.");
        string from = AssetPath(source, allowMissing: false);
        string to = AssetPath(destination, allowMissing: true);
        if (!File.Exists(from)) throw new FileNotFoundException("Select an existing asset.", from);
        if (string.Equals(from, to, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Choose a different asset path.");
        if (File.Exists(to) || Directory.Exists(to)) throw new IOException("The destination already exists.");
        var references = FindReferences(source);
        var warnings = FindSourceWarnings(source);
        return new(source, destination, references, warnings);
    }

    public void Move(string sourcePath, string destinationPath)
    {
        RequireSavedDocument();
        AssetOperationPreview preview = PreviewMove(sourcePath, destinationPath);
        string from = AssetPath(preview.SourcePath, false), to = AssetPath(preview.DestinationPath, true);
        byte[] originalAsset = File.ReadAllBytes(from);
        var changes = ReadChangedScenes(preview.References, preview.SourcePath, preview.DestinationPath);
        bool moved = false;
        ApplyTransaction(changes, () =>
        {
            if (!File.ReadAllBytes(from).AsSpan().SequenceEqual(originalAsset))
                throw new IOException("The source asset changed during the operation. Refresh the Project view and retry.");
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            File.Move(from, to);
            moved = true;
        }, () =>
        {
            if (moved && File.Exists(to)) { Directory.CreateDirectory(Path.GetDirectoryName(from)!); File.Move(to, from); }
        });
    }

    public void RelinkReferences(string missingPath, string replacementPath)
    {
        RequireSavedDocument();
        string missing = Normalize(missingPath), replacement = Normalize(replacementPath);
        string candidate = AssetPath(replacement, false);
        if (!File.Exists(candidate)) throw new FileNotFoundException("The replacement asset does not exist.", candidate);
        ValidatePng(candidate);
        var references = FindReferences(missing);
        if (references.Count == 0) throw new InvalidOperationException("No scene refers to the missing asset.");
        var changes = ReadChangedScenes(references, missing, replacement);
        ApplyTransaction(changes, static () => { }, static () => { });
    }

    public void Delete(string relativePath)
    {
        RequireSavedDocument();
        string path = Normalize(relativePath);
        IReadOnlyList<AssetReference> references = FindReferences(path);
        if (references.Count > 0)
            throw new InvalidOperationException($"Cannot delete a referenced asset. It is used by {references.Count} scene object(s).");
        string full = AssetPath(path, false);
        File.Delete(full);
    }

    public void ReplaceFile(string existingPath, string replacementFilePath)
    {
        RequireSavedDocument();
        string target = AssetPath(Normalize(existingPath), allowMissing: false);
        string replacement = Path.GetFullPath(replacementFilePath);
        EnsureNoLinks(replacement);
        if (!File.Exists(replacement)) throw new FileNotFoundException("Choose an existing replacement PNG.", replacement);
        ValidatePng(replacement);
        if (string.Equals(target, replacement, StringComparison.OrdinalIgnoreCase)) return;
        string temporary = Path.Combine(Path.GetDirectoryName(target)!, "." + Guid.NewGuid().ToString("N") + ".tmp.png");
        try
        {
            File.Copy(replacement, temporary, overwrite: false);
            ValidatePng(temporary);
            File.Move(temporary, target, overwrite: true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }

    private static (List<string> Files, List<string> Folders) CollectAssets(string current, string target)
    {
        List<string> files = [], directories = [];
        var pending = new Stack<string>();
        if (Directory.Exists(current)) pending.Push(current);
        while (pending.TryPop(out string? directory))
        {
            foreach (string path in Directory.EnumerateFileSystemEntries(directory))
            {
                EnsureNoLinks(path);
                if (!Directory.Exists(path)) { files.Add(path); continue; }
                if (string.Equals(path, target, StringComparison.OrdinalIgnoreCase)) continue;
                directories.Add(path);
                pending.Push(path);
            }
        }
        return (files, directories);
    }

    public AssetRootPreview PreviewAssetRoot(string destinationRoot)
    {
        string destination = Normalize(destinationRoot);
        if (!(destination.Equals("Assets", StringComparison.OrdinalIgnoreCase) ||
              destination.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException("The asset root must be Assets or a folder beneath Assets.");
        string target = workspace.ResolveProjectPath(destination);
        RepairPath(workspace.RootDirectory, destination, "Assets");
        string current = Path.GetFullPath(workspace.AssetRootPath);
        if (string.Equals(current, target, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The project already uses this asset root.");
        if (!IsUnder(current, target) && Directory.Exists(target) && Directory.EnumerateFileSystemEntries(target).Any())
            throw new IOException("Choose a new or empty asset-root directory.");

        var (files, _) = CollectAssets(current, target);
        foreach (string file in files)
        {
            string relative = Path.GetRelativePath(current, file);
            string next = Path.Combine(target, relative);
            if (File.Exists(next) && !string.Equals(Path.GetFullPath(next), Path.GetFullPath(file), StringComparison.OrdinalIgnoreCase))
                throw new IOException("The destination asset root contains a file with the same path: " + Relative(next));
        }
        return new(Relative(current), destination, files.Count, References().ToList(), FindSourceWarnings(Relative(current)));
    }

    public void ChangeAssetRoot(string destinationRoot)
    {
        RequireSavedDocument();
        AssetRootPreview preview = PreviewAssetRoot(destinationRoot);
        if (preview.References.Any(item => item.InDirtyDocument))
            throw new InvalidOperationException("Save the open scene before changing the asset root.");
        string current = Path.GetFullPath(workspace.AssetRootPath);
        string targetRelative = Normalize(destinationRoot);
        string target = workspace.ResolveProjectPath(targetRelative);
        var (files, directories) = CollectAssets(current, target);
        var draft = new ProjectDraft(workspace);
        draft.Settings.AssetRoot = targetRelative;
        var changes = new List<SceneChange>();
        foreach (Engine2DSceneEntry entry in workspace.Settings.Scenes)
        {
            string scenePath = workspace.GetScenePath(entry.Id);
            byte[] original = File.ReadAllBytes(scenePath);
            var json = JsonNode.Parse(original)!.AsObject();
            if (json["entities"] is not JsonArray entities) continue;
            bool changed = false;
            foreach (var entity in entities)
            {
                if (entity?["sprite"] is not JsonObject sprite ||
                    sprite["assetPath"]?.GetValue<string>() is not { Length: > 0 } path) continue;
                string relative = Path.GetRelativePath(current, workspace.ResolveAssetPath(path));
                sprite["assetPath"] = Relative(Path.Combine(target, relative));
                changed = true;
            }
            if (changed) changes.Add(new(scenePath, original, JsonSerializer.SerializeToUtf8Bytes(json, SceneJsonOptions)));
        }
        // Publish copies first. The old files remain available until all scenes and the manifest validate.
        var copies = new List<(string Source, string Target)>();
        var created = new List<string>();
        void CreateFolder(string path)
        {
            if (Directory.Exists(path)) return;
            CreateFolder(Path.GetDirectoryName(path)!);
            Directory.CreateDirectory(path);
            created.Add(path);
        }
        ApplyTransaction(changes, () =>
        {
            CreateFolder(target);
            foreach (string directory in directories)
                CreateFolder(Path.Combine(target, Path.GetRelativePath(current, directory)));
            foreach (string file in files)
            {
                string dest = workspace.ResolveProjectPath(Relative(Path.Combine(target, Path.GetRelativePath(current, file))));
                File.Copy(file, dest, overwrite: false);
                copies.Add((file, dest));
            }
        }, () =>
        {
            foreach (var copy in copies) File.Delete(copy.Target);
            foreach (string folder in created.AsEnumerable().Reverse())
                if (!Directory.EnumerateFileSystemEntries(folder).Any()) Directory.Delete(folder);
        }, () => draft.Save());

        foreach (var copy in copies)
            if (File.Exists(copy.Source) && File.ReadAllBytes(copy.Source).AsSpan().SequenceEqual(File.ReadAllBytes(copy.Target)))
                File.Delete(copy.Source);
        RemoveEmptyDirectories(current, preserve: target);
    }

    public void AssignAsset(string entityId, string? relativePath)
    {
        Entity2D entity = session.Scene.Entities.SingleOrDefault(item => item.Id == entityId)
            ?? throw new KeyNotFoundException($"Entity '{entityId}' is not in the open scene.");
        string path = relativePath is null ? string.Empty : Normalize(relativePath);
        if (path.Length > 0)
        {
            string full = AssetPath(path, false);
            if (!File.Exists(full)) throw new FileNotFoundException("The selected asset does not exist.", full);
            ValidatePng(full);
        }
        EditorSession.Pose before = EditorSession.Pose.Read(entity);
        if (path.Length == 0 && entity.Sprite is null) return;
        entity.Sprite ??= new Sprite2D();
        entity.Sprite.AssetPath = path;
        session.FinishEdit(entity, before);
    }

    private List<SceneChange> ReadChangedScenes(IReadOnlyList<AssetReference> references, string from, string to)
    {
        var changes = new List<SceneChange>();
        foreach (IGrouping<string, AssetReference> group in references.GroupBy(item => item.ScenePath, StringComparer.OrdinalIgnoreCase))
        {
            string path = group.Key;
            if (group.Any(item => item.InDirtyDocument))
                throw new InvalidOperationException("Save the open scene and close the Project view before moving or relinking assets.");
            byte[] original = File.ReadAllBytes(path);
            JsonObject json = JsonNode.Parse(original)?.AsObject() ?? throw new InvalidDataException($"Invalid scene JSON: {path}");
            JsonArray entities = json["entities"]?.AsArray() ?? throw new InvalidDataException($"Scene has no entity list: {path}");
            var ids = group.Select(item => item.OwnerId).ToHashSet(StringComparer.Ordinal);
            int changed = 0;
            foreach (JsonNode? node in entities)
            {
                if (node is not JsonObject entity || entity["id"]?.GetValue<string>() is not { } id || !ids.Contains(id)) continue;
                JsonObject? sprite = entity["sprite"] as JsonObject;
                if (sprite is null || sprite["assetPath"]?.GetValue<string>() is not { } asset || !Same(asset, from)) continue;
                sprite["assetPath"] = to;
                changed++;
            }
            if (changed != group.Count()) throw new IOException($"Scene changed externally. Reopen it before changing assets: {path}");
            changes.Add(new(path, original, System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(json, SceneJsonOptions)));
        }
        return changes;
    }

    private static readonly System.Text.Json.JsonSerializerOptions SceneJsonOptions = new() { WriteIndented = true };
    private sealed record SceneChange(string Path, byte[] Original, byte[] Updated);

    private static void ApplyTransaction(IReadOnlyList<SceneChange> changes, Action applyAsset, Action rollbackAsset,
        Action? validate = null)
    {
        var temporary = new List<(string Final, string Stage)>();
        var written = new List<SceneChange>();
        try
        {
            foreach (SceneChange change in changes)
            {
                string stage = change.Path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                File.WriteAllBytes(stage, change.Updated);
                temporary.Add((change.Path, stage));
            }
            foreach (SceneChange change in changes)
                if (!File.ReadAllBytes(change.Path).AsSpan().SequenceEqual(change.Original))
                    throw new IOException("A scene changed while the asset operation was being prepared. Refresh and retry.");
            applyAsset();
            foreach (var item in temporary)
            {
                File.Move(item.Stage, item.Final, true);
                written.Add(changes.Single(change => change.Path == item.Final));
            }
            validate?.Invoke();
        }
        catch
        {
            foreach (SceneChange change in written.AsEnumerable().Reverse())
            {
                string restore = change.Path + "." + Guid.NewGuid().ToString("N") + ".rollback";
                try { File.WriteAllBytes(restore, change.Original); File.Move(restore, change.Path, true); }
                finally { if (File.Exists(restore)) File.Delete(restore); }
            }
            rollbackAsset();
            throw;
        }
        finally { foreach (var item in temporary) if (File.Exists(item.Stage)) File.Delete(item.Stage); }
    }

    private IReadOnlyList<string> FindSourceWarnings(string relativePath)
    {
        string scripts = Path.Combine(workspace.RootDirectory, "Scripts");
        if (!Directory.Exists(scripts)) return [];
        var result = new List<string>();
        foreach (string path in Directory.EnumerateFiles(scripts, "*.cs", new EnumerationOptions
            { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint }))
        {
            EnsureNoLinks(path);
            if (File.ReadAllText(path).Contains(relativePath, StringComparison.OrdinalIgnoreCase))
                result.Add($"C# source {Relative(path)} contains this path. Review it after the move; source text was not rewritten.");
        }
        return result;
    }

    private void RequireSavedDocument()
    {
        if (session.Dirty) throw new InvalidOperationException("Save scene edits before changing project asset files.");
        _ = new ProjectDraft(workspace);
    }

    /// <summary>Reads only the manifest and scene JSON so a damaged project can be repaired before Open.</summary>
    public static IReadOnlyList<ProjectRepair> InspectRepair(string projectRoot)
    {
        string root = Path.GetFullPath(projectRoot);
        string manifest = Path.Combine(root, Engine2DWorkspace.ManifestName);
        using JsonDocument project = JsonDocument.Parse(File.ReadAllBytes(manifest));
        JsonElement settings = project.RootElement;
        string assetRoot = settings.TryGetProperty("assetRoot", out var configured) ? configured.GetString() ?? "Assets" : "Assets";
        string assetDirectory = RepairPath(root, assetRoot, "Assets");
        var repairs = new List<ProjectRepair>();
        foreach (JsonElement entry in settings.GetProperty("scenes").EnumerateArray())
        {
            string id = entry.GetProperty("id").GetString() ?? string.Empty;
            string relativeScene = entry.GetProperty("path").GetString() ?? string.Empty;
            string scenePath = RepairPath(root, relativeScene, "Scenes");
            if (!File.Exists(scenePath))
            {
                repairs.Add(new(RepairKind.MissingScene, id, scenePath, null, relativeScene,
                    $"Scene '{id}' is missing: {relativeScene}"));
                continue;
            }
            using JsonDocument scene = JsonDocument.Parse(File.ReadAllBytes(scenePath));
            if (!scene.RootElement.TryGetProperty("entities", out JsonElement entities) || entities.ValueKind != JsonValueKind.Array) continue;
            foreach (JsonElement entity in entities.EnumerateArray())
            {
                if (!entity.TryGetProperty("sprite", out JsonElement sprite) || sprite.ValueKind != JsonValueKind.Object ||
                    !sprite.TryGetProperty("assetPath", out JsonElement asset) || asset.ValueKind != JsonValueKind.String) continue;
                string path = asset.GetString() ?? string.Empty;
                if (path.Length == 0) continue;
                string full = RepairPath(root, path, "Assets");
                if (!full.StartsWith(assetDirectory.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                        StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"Scene '{id}' has an asset outside assetRoot: {path}");
                if (!File.Exists(full))
                    repairs.Add(new(RepairKind.MissingAsset, id, scenePath,
                        entity.TryGetProperty("id", out JsonElement owner) ? owner.GetString() : null, path,
                        $"Sprite asset '{path}' is missing from scene '{id}'."));
            }
        }
        return repairs;
    }

    /// <summary>Repairs a missing sprite file using JSON only. It never loads game assemblies.</summary>
    public static void RelinkBrokenAsset(string projectRoot, string missingPath, string replacementPath)
    {
        string root = Path.GetFullPath(projectRoot);
        string missing = Normalize(missingPath), replacement = Normalize(replacementPath);
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, Engine2DWorkspace.ManifestName)));
        string assetRoot = manifest.RootElement.TryGetProperty("assetRoot", out var configured) ? configured.GetString() ?? "Assets" : "Assets";
        string assetDirectory = RepairPath(root, assetRoot, "Assets");
        string missingFile = RepairPath(root, missing, "Assets");
        if (!missingFile.StartsWith(assetDirectory.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("The missing asset path is outside the configured asset root.");
        if (File.Exists(missingFile))
            throw new InvalidOperationException("The selected asset still exists. Use Replace or Move instead of repair.");
        string candidate = RepairPath(root, replacement, "Assets");
        if (!candidate.StartsWith(assetDirectory.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase) || !File.Exists(candidate))
            throw new FileNotFoundException("Choose an existing asset inside the configured asset root.", candidate);
        ValidatePng(candidate);
        var changes = new List<SceneChange>();
        foreach (JsonElement entry in manifest.RootElement.GetProperty("scenes").EnumerateArray())
        {
            string scenePath = RepairPath(root, entry.GetProperty("path").GetString() ?? string.Empty, "Scenes");
            if (!File.Exists(scenePath)) continue;
            byte[] original = File.ReadAllBytes(scenePath);
            JsonObject json = JsonNode.Parse(original)?.AsObject() ?? throw new InvalidDataException($"Invalid scene JSON: {scenePath}");
            JsonArray? entities = json["entities"] as JsonArray;
            if (entities is null) continue;
            bool changed = false;
            foreach (JsonNode? node in entities)
                if (node is JsonObject entity && entity["sprite"] is JsonObject sprite &&
                    sprite["assetPath"]?.GetValue<string>() is { } path && Same(path, missing))
                { sprite["assetPath"] = replacement; changed = true; }
            if (changed) changes.Add(new(scenePath, original, System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(json, SceneJsonOptions)));
        }
        if (changes.Count == 0) throw new InvalidOperationException("No scene references this missing asset.");
        ApplyTransaction(changes, static () => { }, static () => { });
    }

    /// <summary>Relinks a missing scene registration to an existing scene without loading project code.</summary>
    public static void RelinkMissingScene(string projectRoot, string sceneId, string replacementPath)
    {
        string root = Path.GetFullPath(projectRoot);
        string path = Normalize(replacementPath);
        string full = RepairPath(root, path, "Scenes");
        _ = Scene2D.Load(full);
        string manifestPath = Path.Combine(root, Engine2DWorkspace.ManifestName);
        byte[] original = File.ReadAllBytes(manifestPath);
        JsonObject manifest = JsonNode.Parse(original)?.AsObject() ?? throw new InvalidDataException("Invalid project manifest.");
        JsonArray scenes = manifest["scenes"]?.AsArray() ?? throw new InvalidDataException("Project has no scene catalog.");
        JsonObject? entry = scenes.OfType<JsonObject>().SingleOrDefault(item =>
            string.Equals(item["id"]?.GetValue<string>(), sceneId, StringComparison.OrdinalIgnoreCase));
        if (entry is null) throw new KeyNotFoundException($"Scene '{sceneId}' is not registered.");
        if (File.Exists(RepairPath(root, entry["path"]!.GetValue<string>(), "Scenes")))
            throw new InvalidOperationException("The original scene is available. Reopen the project.");
        if (scenes.OfType<JsonObject>().Any(item => Same(item["path"]!.GetValue<string>(), path)))
            throw new InvalidOperationException("This scene file is already registered.");
        entry["path"] = path;
        var change = new SceneChange(manifestPath, original, System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(manifest, SceneJsonOptions));
        ApplyTransaction([change], static () => { }, static () => { });
    }

    private static string RepairPath(string root, string path, string expectedFolder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string normalized = path.Replace('\\', '/');
        if (Path.IsPathRooted(normalized) || normalized.Split('/').Any(part => part is "" or "." or ".." || part.Contains(':')) ||
            !(normalized.Equals(expectedFolder, StringComparison.OrdinalIgnoreCase) || normalized.StartsWith(expectedFolder + "/", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException($"Path '{path}' must be inside {expectedFolder}/.");
        string full = Path.GetFullPath(Path.Combine(root, normalized));
        string current = root;
        foreach (string part in Path.GetRelativePath(root, full).Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
        {
            if (part.Length == 0) continue;
            current = Path.Combine(current, part);
            FileSystemInfo? info = Directory.Exists(current) ? new DirectoryInfo(current) : File.Exists(current) ? new FileInfo(current) : null;
            if (info is not null && (info.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException($"Repair cannot follow links: {current}");
        }
        return full;
    }

    private string AssetPath(string relative, bool allowMissing)
    {
        string full = workspace.ResolveAssetPath(relative);
        if (!allowMissing && !File.Exists(full) && !Directory.Exists(full)) throw new FileNotFoundException("The asset path does not exist.", full);
        return full;
    }

    private static void EnsureNoLinks(string path)
    {
        if (!File.Exists(path) && !Directory.Exists(path)) return;
        FileSystemInfo info = Directory.Exists(path) ? new DirectoryInfo(path) : new FileInfo(path);
        if ((info.Attributes & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException($"Project assets cannot use links: {path}");
    }

    private static bool IsUnder(string path, string root)
    {
        path = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar);
        root = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar);
        return string.Equals(path, root, StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
    }

    private static void RemoveEmptyDirectories(string directory, string preserve)
    {
        if (!Directory.Exists(directory) || string.Equals(Path.GetFullPath(directory), Path.GetFullPath(preserve), StringComparison.OrdinalIgnoreCase)) return;
        foreach (string child in Directory.EnumerateDirectories(directory))
            if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) == 0) RemoveEmptyDirectories(child, preserve);
        if (!Directory.EnumerateFileSystemEntries(directory).Any() && !IsUnder(preserve, directory))
            Directory.Delete(directory);
    }

    private string Relative(string path) => Path.GetRelativePath(workspace.RootDirectory, path).Replace('\\', '/');
    private static string Normalize(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string value = path.Replace('\\', '/');
        if (Path.IsPathRooted(value) || value.Split('/').Any(part => part is "" or "." or ".." || part.Contains(':')))
            throw new InvalidDataException("Choose a valid project-relative asset path.");
        return value;
    }
    private static bool Same(string first, string second) => string.Equals(first.Replace('\\', '/'), second.Replace('\\', '/'), StringComparison.OrdinalIgnoreCase);
    private static void ValidatePng(string path)
    {
        if (!string.Equals(Path.GetExtension(path), ".png", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Only PNG files can be assigned to a sprite.");
        try { _ = PngTextureLoader.Load(path); }
        catch (ArgumentException ex) { throw new InvalidDataException($"Invalid PNG: {path}", ex); }
    }
}
