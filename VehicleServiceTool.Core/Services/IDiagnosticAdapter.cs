using VehicleServiceTool.Models;

namespace VehicleServiceTool.Services;

public interface IDiagnosticAdapter
{
    bool IsConnected { get; }
    DiagnosticCapabilities Capabilities { get; }

    Task ConnectAsync(CancellationToken cancellationToken = default);
    Task<VehicleIdentity> ReadVehicleAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DiagnosticCode>> ReadFaultsAsync(CancellationToken cancellationToken = default);
    Task<MaintenanceStatus> ReadMaintenanceStatusAsync(CancellationToken cancellationToken = default);
    Task<bool> ResetServiceReminderAsync(CancellationToken cancellationToken = default);
}
