using LandRoverServiceTool.Models;

namespace LandRoverServiceTool.Services;

public sealed class VehicleCatalog
{
    private readonly IReadOnlyList<VehicleCatalogEntry> entries =
    [
        new("Land Rover", "Defender", 1990, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAL" }),
        new("Land Rover", "Discovery", 1989, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAL" }),
        new("Land Rover", "Discovery 4", 2009, 2016, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAL" }),
        new("Land Rover", "Freelander", 1997, 2015, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAL" }),
        new("Land Rover", "Range Rover", 1970, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAL" }),
        new("Land Rover", "Range Rover Sport", 2005, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAL" }),
        new("Land Rover", "Range Rover Evoque", 2011, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAL" }),
        new("Land Rover", "Range Rover Velar", 2017, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAL" }),
        new("Jaguar", "XE", 2015, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAJ" }),
        new("Jaguar", "XF", 2007, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAJ" }),
        new("Jaguar", "XJ", 1968, 2019, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAJ" }),
        new("Jaguar", "F-PACE", 2016, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAD" }),
        new("Jaguar", "E-PACE", 2017, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAD" }),
        new("Jaguar", "F-TYPE", 2013, 2026, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAJ" })
    ];

    public VehicleCatalogEntry? Find(VehicleSnapshot vehicle) => entries.FirstOrDefault(entry => entry.Matches(vehicle));
}