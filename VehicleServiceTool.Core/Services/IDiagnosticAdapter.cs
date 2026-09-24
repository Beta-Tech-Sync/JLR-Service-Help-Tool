using VehicleServiceTool.Models;

namespace VehicleServiceTool.Services;

public interface IDiagnosticAdapter
{
    bool IsConnected { get; }
    DiagnosticCapabilities Capabilities { get; }
    
    Task ConnectAsync(CancellationToken cancellationToken = default);
    Task<VehicleIdentity> ReadVehicleAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServiceCode>> ReadActiveServiceCodesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MaintenanceRecord>> ReadMaintenanceHistoryAsync(CancellationToken cancellationToken = default);
    Task<bool> ResetServiceCodesAsync(CancellationToken cancellationToken = default);
}
