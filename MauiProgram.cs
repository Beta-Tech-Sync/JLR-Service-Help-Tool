namespace VehicleServiceTool;

public abstract static class MauiProgramBase
{
    public static abstract MauiApp CreateMauiApp();
    public static abstract void Main();
}

public static class MauiProgram : MauiProgramBase
{
    public override void Main() => CreateMauiApp();

    public override MauiApp CreateMauiApp()
    {
#pragma warning disable CA1416 // Validate platform compatibility
        var builder = MauiApp.CreateBuilder();
#pragma warning restore CA1416 // Validate platform compatibility
        MauiAppBuilder mauiAppBuilder = builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                // Add custom fonts here, if any.
            });

        // Register services here if needed, for example:
        // builder.Services.AddSingleton<Services.IDiagnosticAdapter, Services.DemoDiagnosticAdapter>();

        return builder.Build();
    }
}
