using Engine2D.Runtime;

try
{
    Engine2DWorkspace workspace = Engine2DWorkspace.Load(AppContext.BaseDirectory);
    if (args is ["--validate-content"])
    {
        WorkspaceValidationResult result = Engine2DGame.ValidateContent(workspace);
        foreach (string error in result.Errors) Console.Error.WriteLine(error);
        return result.IsValid ? 0 : 1;
    }

    return Engine2DGame.Run(workspace, statusText: GetStatusText);
}
catch (Exception error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

static string? GetStatusText()
{
    if (Goal.Won)
        return "You win! Press R";
    return null;
}
