namespace VehicleServiceTool.Models;

public sealed record VehicleIdentity(
    string VIN,
    string Make,
    string Model,
    int? Year,
    string? EngineType,
    string? Transmission)
{
    public string DisplayName => string.Join(" ", new[]
    {
        Make,
        Model,
        Year?.ToString(),
        EngineType
    }.Where(v => !string.IsNullOrWhiteSpace(v)));
}
