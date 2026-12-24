using System.Text;
using System.Text.RegularExpressions;
using Engine2D.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Workshop;

internal sealed record ScriptEntry(string TypeId, string ClassName, string RelativePath, bool IsScene = false, bool IsBuiltIn = false)
{
    public override string ToString() => $"{ClassName} ({TypeId})";
}

/// <summary>Finds attributed script types without loading project assemblies.</summary>
internal sealed class ScriptCatalog
{
    private static readonly Regex ValidId = new(@"^[a-z][a-z0-9]*(?:[._-][a-z0-9]+)*\z", RegexOptions.CultureInvariant);
    private readonly string root;

    public IReadOnlyList<ScriptEntry> Scripts { get; }
    public IReadOnlyList<string> Files { get; }
    public IReadOnlyList<string> Errors { get; }
    private readonly HashSet<string> knownIds;
    private readonly HashSet<string> classNames;

    private ScriptCatalog(string root, IReadOnlyList<ScriptEntry> scripts, IReadOnlyList<string> files,
        IReadOnlyList<string> errors, HashSet<string> knownIds, HashSet<string> classNames)
    {
        this.root = root;
        Scripts = scripts;
        Files = files;
        Errors = errors;
        this.knownIds = knownIds;
        this.classNames = classNames;
    }

    public static ScriptCatalog Scan(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        string fullRoot = Path.GetFullPath(root);
        if (!Directory.Exists(fullRoot))
            throw new DirectoryNotFoundException($"Game folder does not exist: {fullRoot}");

        string scriptsRoot = Path.Combine(fullRoot, "Scripts");
        if (!Directory.Exists(scriptsRoot))
        {
            HashSet<string> builtInIds = new(StringComparer.Ordinal) { "engine2d.scene-button" };
            HashSet<string> builtInNames = new(StringComparer.Ordinal) { "SceneButton" };
            return new(fullRoot,
                [new("engine2d.scene-button", "Engine2D.SceneButton", "Engine2D built-in: SceneButton", IsBuiltIn: true)],
                [], [], builtInIds, builtInNames);
        }

        RejectLink(scriptsRoot);
        List<string> files = [];
        Stack<string> folders = new();
        folders.Push(scriptsRoot);
        while (folders.TryPop(out string? folder))
        {
            foreach (string path in Directory.EnumerateFileSystemEntries(folder))
            {
                RejectLink(path);
                if (Directory.Exists(path))
                {
                    folders.Push(path);
                    continue;
                }
                if (string.Equals(Path.GetExtension(path), ".cs", StringComparison.OrdinalIgnoreCase))
                    files.Add(Path.GetRelativePath(fullRoot, path).Replace('\\', '/'));
            }
        }

        string[] orderedFiles = files.Order(StringComparer.OrdinalIgnoreCase).ToArray();
        List<ScriptEntry> entries = [];
        List<string> errors = [];
        HashSet<string> knownIds = new(StringComparer.Ordinal) { "engine2d.scene-button" };
        HashSet<string> duplicates = new(StringComparer.Ordinal);
        HashSet<string> classNames = new(StringComparer.Ordinal) { "SceneButton" };
        foreach (string path in orderedFiles)
        {
            string absolute = ResolveFile(fullRoot, path);
            var tree = CSharpSyntaxTree.ParseText(File.ReadAllText(absolute), path: path);
            foreach (var type in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
                if (type.Parent is CompilationUnitSyntax) classNames.Add(type.Identifier.ValueText);
            foreach (ClassDeclarationSyntax declaration in tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>())
            {
                string? id;
                try { id = GetScriptId(declaration); }
                catch (InvalidDataException error) { errors.Add($"{path}: {error.Message}"); continue; }
                if (id is null) continue;
                if (!knownIds.Add(id) && duplicates.Add(id))
                    errors.Add($"Duplicate script ID '{id}' in {path}. Resolve the duplicate before attaching.");
                bool scene = Implements(declaration, nameof(ISceneScript));
                bool game = Implements(declaration, nameof(IGameScript));
                if (!scene && !game) continue;
                if (string.IsNullOrWhiteSpace(id))
                {
                    errors.Add($"{path}: Script '{NameOf(declaration)}' has an empty type ID.");
                    continue;
                }
                if (!IsPublicConcreteNonGeneric(declaration) || !HasPublicDefaultConstructor(declaration))
                {
                    errors.Add($"{path}: Script '{NameOf(declaration)}' must be a public, concrete, nongeneric class with a public parameterless constructor.");
                    continue;
                }
                if (game && scene)
                {
                    errors.Add($"{path}: Script '{NameOf(declaration)}' cannot implement both IGameScript and ISceneScript.");
                    continue;
                }
                entries.Add(new(id, NameOf(declaration), path, scene));
            }
        }

        entries.RemoveAll(entry => duplicates.Contains(entry.TypeId) && !entry.IsBuiltIn);
        entries.Add(new("engine2d.scene-button", "Engine2D.SceneButton", "Engine2D built-in: SceneButton", IsBuiltIn: true));
        return new(fullRoot, entries, orderedFiles, errors, knownIds, classNames);
    }

    public ScriptEntry Create(string className, string typeId, bool isScene = false)
    {
        if (!SyntaxFacts.IsValidIdentifier(className) || SyntaxFacts.GetKeywordKind(className) != SyntaxKind.None ||
            className is "Program" or "GameScript" or "GameScriptAttribute" or "IGameScript" or "ISceneScript" or "GameContext" or "SceneContext")
            throw new ArgumentException("Enter a valid C# class name.", nameof(className));
        if (!ValidId.IsMatch(typeId))
            throw new ArgumentException("Use a lowercase script ID such as 'game.player'.", nameof(typeId));
        if (knownIds.Contains(typeId))
            throw new InvalidOperationException($"A script already uses ID '{typeId}'.");
        if (classNames.Contains(className))
            throw new InvalidOperationException($"A type named '{className}' already exists.");
        if (Files.Any(path => string.Equals(Path.GetFileNameWithoutExtension(path), className, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"A C# file named '{className}.cs' already exists.");

        string scriptsRoot = Path.Combine(root, "Scripts");
        if (Directory.Exists(scriptsRoot)) RejectLink(scriptsRoot);
        Directory.CreateDirectory(scriptsRoot);
        string path = Path.Combine(scriptsRoot, className + ".cs");
        string source = isScene
            ? $$"""
              using Engine2D.Core;

              [GameScript("{{typeId}}")]
              public sealed class {{className}} : ISceneScript
              {
                  public void OnEnter(SceneContext context) { }
                  public void OnUpdate(SceneContext context, float deltaTime) { }
                  public void OnExit(SceneContext context) { }
              }
              """
            : $$"""
              using Engine2D.Core;

              [GameScript("{{typeId}}")]
              public sealed class {{className}} : IGameScript
              {
                  public void OnUpdate(GameContext context, float deltaTime) { }
              }
              """;

        using FileStream file = new(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        try
        {
            file.Write(Encoding.UTF8.GetBytes(source + Environment.NewLine));
            file.Flush();
        }
        catch
        {
            file.Dispose();
            File.Delete(path);
            throw;
        }
        knownIds.Add(typeId);
        classNames.Add(className);
        return new(typeId, className, $"Scripts/{className}.cs", isScene);
    }

    private static string ResolveFile(string root, string relativePath)
    {
        string path = Path.GetFullPath(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        string prefix = Path.TrimEndingDirectorySeparator(root) + Path.DirectorySeparatorChar;
        if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Script path leaves the project folder: '{relativePath}'.");
        return path;
    }

    private static void RejectLink(string path)
    {
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException($"Script folders cannot contain links: '{path}'.");
    }

    private static bool IsPublicConcreteNonGeneric(ClassDeclarationSyntax declaration) =>
        declaration.Modifiers.Any(SyntaxKind.PublicKeyword) &&
        !declaration.Modifiers.Any(SyntaxKind.AbstractKeyword) &&
        declaration.TypeParameterList is null &&
        !declaration.Ancestors().OfType<ClassDeclarationSyntax>().Any(parent =>
            parent.TypeParameterList is not null || !parent.Modifiers.Any(SyntaxKind.PublicKeyword));

    private static bool HasPublicDefaultConstructor(ClassDeclarationSyntax declaration) =>
        (declaration.ParameterList is null || declaration.ParameterList.Parameters.Count == 0) &&
        !declaration.Members.OfType<ConstructorDeclarationSyntax>().Any(c => !c.Modifiers.Any(SyntaxKind.StaticKeyword)) ||
        declaration.Members.OfType<ConstructorDeclarationSyntax>().Any(constructor =>
            constructor.Modifiers.Any(SyntaxKind.PublicKeyword) && constructor.ParameterList.Parameters.Count == 0);

    private static bool Implements(ClassDeclarationSyntax declaration, string interfaceName) =>
        declaration.BaseList?.Types.Any(type => FinalIdentifier(type.Type) == interfaceName) == true;

    private static string FinalIdentifier(TypeSyntax type) => type switch
    {
        IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
        QualifiedNameSyntax qualified => qualified.Right.Identifier.ValueText,
        AliasQualifiedNameSyntax alias => alias.Name.Identifier.ValueText,
        _ => string.Empty
    };

    private static string? GetScriptId(ClassDeclarationSyntax declaration)
    {
        foreach (AttributeSyntax attribute in declaration.AttributeLists.SelectMany(list => list.Attributes))
        {
            if (FinalIdentifier(attribute.Name) is not ("GameScript" or "GameScriptAttribute")) continue;
            if (attribute.ArgumentList?.Arguments is [{ Expression: LiteralExpressionSyntax literal }] &&
                literal.IsKind(SyntaxKind.StringLiteralExpression))
                return literal.Token.ValueText;
            throw new InvalidDataException($"Script '{NameOf(declaration)}' must use a constant string GameScript ID.");
        }
        return null;
    }

    private static string NameOf(ClassDeclarationSyntax declaration)
    {
        List<string> names = [declaration.Identifier.ValueText];
        foreach (SyntaxNode parent in declaration.Ancestors())
        {
            if (parent is BaseNamespaceDeclarationSyntax space)
                names.AddRange(space.Name.ToString().Split('.').Reverse());
            else if (parent is ClassDeclarationSyntax enclosing)
                names.Add(enclosing.Identifier.ValueText);
        }
        names.Reverse();
        return string.Join('.', names);
    }
}
