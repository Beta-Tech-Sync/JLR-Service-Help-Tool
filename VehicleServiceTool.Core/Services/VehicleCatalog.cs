using VehicleServiceTool.Models;

namespace VehicleServiceTool.Services;

public sealed class VehicleSupportMatrix
{
    private readonly IReadOnlyList<SupportedVehicle> entries =
    [
        new("Universal Motors", "Demo Vehicle", 2010, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DEMO" }),
        new("Toyota", "Camry", 2010, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "JT" }),
        new("Honda", "Accord", 2010, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "JH" }),
        new("Ford", "F-150", 2010, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "1FT" }),
        new("Chevrolet", "Silverado", 2010, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "3GC" }),
        new("BMW", "3 Series", 2010, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "WBA" }),
        new("Mercedes", "C-Class", 2010, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "WDD" }),
        new("Audi", "A4", 2010, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "WAU" }),
        new("Volkswagen", "Passat", 2010, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "WVW" }),
        new("Nissan", "Altima", 2010, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "1N1" }),
        new("Hyundai", "Elantra", 2010, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "KMH" })
    ];

    public SupportedVehicle? FindVehicle(VehicleIdentity vehicle) 
        => entries.FirstOrDefault(entry => entry.Matches(vehicle));

    public bool IsVehicleSupported(VehicleIdentity vehicle) 
        => FindVehicle(vehicle) is not null;
}