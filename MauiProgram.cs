namespace LandRoverServiceTool;

public static class MauiProgram
{
    public static void Main() => CreateMauiApp();

    public static MauiApp CreateMauiApp()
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
