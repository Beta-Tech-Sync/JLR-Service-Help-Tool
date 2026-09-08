using LandRoverServiceTool.Models;

namespace LandRoverServiceTool.Services;

public interface IDiagnosticAdapter
{
    bool IsConnected { get; }
    bool SupportsServiceReset { get; }
    DiagnosticCapabilities Capabilities { get; }
    Task ConnectAsync(CancellationToken cancellationToken = default);
    Task<VehicleSnapshot> ReadVehicleAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DiagnosticCode>> ReadFaultsAsync(CancellationToken cancellationToken = default);
    Task<MaintenanceStatus> ReadMaintenanceAsync(CancellationToken cancellationToken = default);
    Task<bool> ResetServiceReminderAsync(CancellationToken cancellationToken = default);
}
