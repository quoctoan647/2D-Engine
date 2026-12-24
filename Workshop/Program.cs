namespace Workshop;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static int Main(string[] args)
    {
        if (args is ["--script-metadata", var path])
            return ScriptMetadataProbe.Run(path);
        if (args is ["--script-validate", var assembly, var typeId, var valuesFile])
            return ScriptMetadataProbe.Validate(assembly, typeId, valuesFile);

        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
        return 0;
    }
}
