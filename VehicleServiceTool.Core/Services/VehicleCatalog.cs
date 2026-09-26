using VehicleServiceTool.Models;

namespace VehicleServiceTool.Services;

public sealed class VehicleCatalog
{
    private readonly IReadOnlyList<VehicleCatalogEntry> entries =
    [
        new("Demo", "Vehicle", 2010, 2026,
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DEMO" },
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "V6", "V8" }),
        new("Land Rover", "Discovery 4", 2010, 2016,
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAL" },
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "V6", "V8" }),
        new("Land Rover", "Range Rover Sport", 2010, 2016,
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAL", "SALLS" },
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "V6", "V8" }),
        new("Land Rover", "Range Rover", 2010, 2016,
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAL", "SCA" },
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "V6", "V8" }),
        new("Jaguar", "XF", 2010, 2016,
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAJ" },
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "V6", "V8" }),
        new("Jaguar", "XJ", 2010, 2016,
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SAJ" },
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "V6", "V8" })
    ];

    public VehicleCatalogEntry? Find(VehicleIdentity vehicle) =>
        entries.FirstOrDefault(entry => entry.Matches(vehicle));
}
