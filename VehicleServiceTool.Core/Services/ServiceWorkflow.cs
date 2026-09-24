using VehicleServiceTool.Models;

namespace VehicleServiceTool.Services;

public sealed class ServiceResetWorkflow(IDiagnosticAdapter adapter)
{
    public IDiagnosticAdapter Adapter => adapter;

    public Task ConnectAsync(CancellationToken cancellationToken = default) 
        => adapter.ConnectAsync(cancellationToken);

    public Task<VehicleIdentity> ReadVehicleAsync(CancellationToken cancellationToken = default) 
        => adapter.ReadVehicleAsync(cancellationToken);

    public Task<IReadOnlyList<ServiceCode>> ReadActiveServiceCodesAsync(CancellationToken cancellationToken = default) 
        => adapter.ReadActiveServiceCodesAsync(cancellationToken);

    public Task<IReadOnlyList<MaintenanceRecord>> ReadMaintenanceHistoryAsync(CancellationToken cancellationToken = default) 
        => adapter.ReadMaintenanceHistoryAsync(cancellationToken);

    public async Task<bool> ResetServiceCodesAsync(
        IReadOnlyList<MaintenanceRecord> completedMaintenance,
        bool disclaimerAccepted,
        CancellationToken cancellationToken = default)
    {
        if (!disclaimerAccepted)
            throw new InvalidOperationException("You must accept the disclaimer before resetting service codes.");

        if (!adapter.Capabilities.ResetServiceCodes)
            throw new NotSupportedException("This diagnostic adapter does not support service code reset.");

        if (completedMaintenance.Count == 0)
            throw new InvalidOperationException("At least one maintenance task must be marked as completed.");

        var allMaintenanceConfirmed = completedMaintenance.All(m => m.IsConfirmed);
        if (!allMaintenanceConfirmed)
            throw new InvalidOperationException("All completed maintenance tasks must have a completion date.");

        return await adapter.ResetServiceCodesAsync(cancellationToken);
    }
}
