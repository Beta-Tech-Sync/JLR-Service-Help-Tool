namespace VehicleServiceTool.Models;

public sealed record SupportedVehicle(
    string Make,
    string Model,
    int FirstYear,
    int LastYear,
    IReadOnlySet<string> VINPrefixes)
{
    public bool Matches(VehicleIdentity vehicle)
    {
        var yearMatches = vehicle.Year is null ||
                         (vehicle.Year.Value >= FirstYear && vehicle.Year.Value <= LastYear);
        var makeModelMatch = string.Equals(vehicle.Make, Make, StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(vehicle.Model, Model, StringComparison.OrdinalIgnoreCase);
        var vinMatches = VINPrefixes.Count == 0 || VINPrefixes.Any(prefix =>
            vehicle.VIN.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));

        return yearMatches && makeModelMatch && vinMatches;
    }
}