namespace LandRoverServiceTool.Models;

public sealed record VehicleSnapshot(
    string Vin,
    string Manufacturer,
    string Brand,
    string Model,
    int? ModelYear,
    string Engine,
    bool ServiceReminderActive)
{
    public string Description => string.Join(" ", new[]
    {
        Brand,
        Model,
        ModelYear?.ToString(),
        Engine
    }.Where(value => !string.IsNullOrWhiteSpace(value)));
}
