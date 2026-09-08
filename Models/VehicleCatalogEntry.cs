namespace LandRoverServiceTool.Models;

public sealed record VehicleCatalogEntry(
    string Brand,
    string Model,
    int FirstModelYear,
    int LastModelYear,
    IReadOnlySet<string> WmiPrefixes)
{
    public bool Matches(VehicleSnapshot vehicle)
    {
        var yearMatches = vehicle.ModelYear is null ||
                           (vehicle.ModelYear.Value >= FirstModelYear && vehicle.ModelYear.Value <= LastModelYear);
        var identityMatches = string.Equals(vehicle.Brand, Brand, StringComparison.OrdinalIgnoreCase) &&
                              string.Equals(vehicle.Model, Model, StringComparison.OrdinalIgnoreCase);
        var vinMatches = WmiPrefixes.Count == 0 || WmiPrefixes.Any(prefix =>
            vehicle.Vin.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));

        return yearMatches && identityMatches && vinMatches;
    }
}