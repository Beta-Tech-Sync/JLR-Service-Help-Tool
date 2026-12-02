namespace VehicleServiceTool
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
#pragma warning disable CA1416 // Validate platform compatibility
            var builder = MauiApp.CreateBuilder();
#pragma warning restore CA1416 // Validate platform compatibility
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    // Add custom fonts here, if any.
                });

            builder.Services.AddSingleton<Services.IDiagnosticAdapter, Services.DemoDiagnosticAdapter>();
            builder.Services.AddSingleton<Services.ServiceWorkflow>();
            builder.Services.AddSingleton<Services.VehicleCatalog>();
            builder.Services.AddTransient<Views.MainPage>();

            return builder.Build();
        }
    }
}
