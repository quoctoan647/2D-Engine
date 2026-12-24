namespace Workshop;

/// <summary>Copies a trusted C# gameplay script into a project's Scripts folder without editing its bootstrap.</summary>
internal static class ScriptImporter
{
    public static string Import(string projectRoot, string sourceFile)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceFile);

        string root = Path.GetFullPath(projectRoot);
        if (!Directory.Exists(root)) throw new DirectoryNotFoundException($"Game folder does not exist: {root}");
        string source = Path.GetFullPath(sourceFile);
        if (!File.Exists(source)) throw new FileNotFoundException("Choose an existing C# source file.", source);
        if (!string.Equals(Path.GetExtension(source), ".cs", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Choose a C# source file (.cs).");
        RejectLinks(source, requireExists: true);

        string scriptsRoot = Path.Combine(root, "Scripts");
        RejectLinks(scriptsRoot, requireExists: false);
        Directory.CreateDirectory(scriptsRoot);

        string fileName = Path.GetFileName(source);
        string relative = Path.Combine("Scripts", fileName).Replace('\\', '/');
        string destination = Path.GetFullPath(Path.Combine(scriptsRoot, fileName));
        string prefix = Path.TrimEndingDirectorySeparator(root) + Path.DirectorySeparatorChar;
        if (!destination.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("The script destination leaves the game folder.");
        RejectLinks(destination, requireExists: false);

        if (string.Equals(source, destination, StringComparison.OrdinalIgnoreCase)) return relative;
        if (File.Exists(destination) || Directory.Exists(destination))
            throw new IOException($"A script named '{fileName}' already exists. Choose or rename the existing file first.");

        byte[] contents = File.ReadAllBytes(source);
        string temporaryName = $".import-{Guid.NewGuid():N}.cs";
        string temporary = Path.Combine(scriptsRoot, temporaryName);
        try
        {
            using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                output.Write(contents);

            ScriptCatalog catalog = ScriptCatalog.Scan(root);
            string stagedPath = Path.Combine("Scripts", temporaryName).Replace('\\', '/');
            ScriptEntry[] imported = catalog.Scripts
                .Where(entry => string.Equals(entry.RelativePath, stagedPath, StringComparison.OrdinalIgnoreCase))
                .ToArray();
            if (imported.Length == 0 || catalog.Errors.Count != 0)
            {
                string details = catalog.Errors.Count == 0
                    ? "The file does not contain an eligible public [GameScript] implementation."
                    : string.Join(Environment.NewLine, catalog.Errors).Replace(stagedPath, relative);
                throw new InvalidDataException($"Cannot import '{fileName}'. {details}");
            }

            if (File.Exists(destination) || Directory.Exists(destination))
                throw new IOException($"A script named '{fileName}' was created while importing. The existing file was kept.");
            File.Move(temporary, destination, overwrite: false);
            return relative;
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    private static void RejectLinks(string path, bool requireExists)
    {
        string full = Path.GetFullPath(path);
        var existing = new Stack<string>();
        for (DirectoryInfo? current = new(Path.GetDirectoryName(full)!);
             current is not null;
             current = current.Parent)
        {
            if (current.Exists) existing.Push(current.FullName);
            else if (requireExists) throw new DirectoryNotFoundException(current.FullName);
        }

        if (requireExists && !File.Exists(full)) throw new FileNotFoundException("Choose an existing C# source file.", full);
        while (existing.TryPop(out string? directory))
            if ((File.GetAttributes(directory) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException($"Script import cannot traverse a project link: {directory}");

        if (File.Exists(full) && (File.GetAttributes(full) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException($"Script import cannot read a linked source file: {full}");
        if (Directory.Exists(full) && (File.GetAttributes(full) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException($"Script import cannot write through a linked folder: {full}");
    }
}
