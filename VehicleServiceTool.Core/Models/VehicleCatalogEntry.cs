namespace VehicleServiceTool.Models;

public sealed record VehicleCatalogEntry(
    string Brand,
    string Model,
    int FirstModelYear,
    int LastModelYear,
    IReadOnlySet<string> VinPrefixes,
    IReadOnlySet<string> EngineFamilies)
{
    public bool Matches(VehicleIdentity vehicle)
    {
        var yearMatches = vehicle.Year is not null &&
            vehicle.Year.Value >= FirstModelYear &&
            vehicle.Year.Value <= LastModelYear;
        var makeModelMatches =
            string.Equals(vehicle.Make, Brand, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(vehicle.Model, Model, StringComparison.OrdinalIgnoreCase);
        var vinMatches = VinPrefixes.Count == 0 || VinPrefixes.Any(prefix =>
            vehicle.VIN.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        var engineMatches = vehicle.EngineType is not null &&
            EngineFamilies.Any(family => vehicle.EngineType.Contains(family, StringComparison.OrdinalIgnoreCase));

        return yearMatches && makeModelMatches && vinMatches && engineMatches;
    }
}
