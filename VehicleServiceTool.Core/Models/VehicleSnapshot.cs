namespace VehicleServiceTool.Models;

public sealed record VehicleIdentity(
    string VIN,
    string Make,
    string Model,
    int? Year,
    string? EngineType,
    string? Transmission,
    bool ServiceReminderActive = true)
{
    public string Vin => VIN;

    public string Description => DisplayName;

    public string DisplayName => string.Join(" ", new[]
    {
        Model,
        Year?.ToString(),
        EngineType
    }.Where(value => !string.IsNullOrWhiteSpace(value)));
}
