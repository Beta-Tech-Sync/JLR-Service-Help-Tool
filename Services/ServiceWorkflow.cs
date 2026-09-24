using LandRoverServiceTool.Models;

namespace LandRoverServiceTool.Services;

public sealed class ServiceWorkflow(IDiagnosticAdapter adapter)
{
    public IDiagnosticAdapter Adapter => adapter;

    public Task ConnectAsync(CancellationToken cancellationToken = default) => adapter.ConnectAsync(cancellationToken);
    public Task<VehicleSnapshot> ReadVehicleAsync(CancellationToken cancellationToken = default) => adapter.ReadVehicleAsync(cancellationToken);
    public Task<IReadOnlyList<DiagnosticCode>> ReadFaultsAsync(CancellationToken cancellationToken = default) => adapter.ReadFaultsAsync(cancellationToken);
    public Task<MaintenanceStatus> ReadMaintenanceAsync(CancellationToken cancellationToken = default) => adapter.ReadMaintenanceAsync(cancellationToken);

    public async Task<bool> ResetServiceReminderAsync(
        MaintenanceStatus maintenance,
        bool vehicleCatalogMatch,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!adapter.IsConnected)
            throw new InvalidOperationException("Connect an adapter before attempting a service reset.");

        if (!adapter.Capabilities.ResetServiceReminder)
            throw new NotSupportedException("This adapter does not support the JLR service-reset command.");

        if (!vehicleCatalogMatch)
            throw new InvalidOperationException("Reset is blocked because this vehicle is not verified in the local catalog.");

        if (!maintenance.IsResetReady)
            throw new InvalidOperationException("Reset is blocked until oil level is normal, the oil filter is confirmed replaced, and the service is confirmed complete.");

        var resetExecuted = await adapter.ResetServiceReminderAsync(cancellationToken);
        if (!resetExecuted)
            return false;

        cancellationToken.ThrowIfCancellationRequested();

        var vehicleAfterReset = await adapter.ReadVehicleAsync(cancellationToken);
        if (vehicleAfterReset.ServiceReminderActive)
            throw new InvalidOperationException("The adapter reported success, but the service reminder is still active.");

        return true;
    }
}
