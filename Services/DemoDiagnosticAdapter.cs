using LandRoverServiceTool.Models;

namespace LandRoverServiceTool.Services;

public sealed class DemoDiagnosticAdapter : IDiagnosticAdapter
{
    public bool IsConnected { get; private set; }
    public bool SupportsServiceReset => false;
    public DiagnosticCapabilities Capabilities => new(true, true, false, false);

    public Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        IsConnected = true;
        return Task.CompletedTask;
    }

    public Task<VehicleSnapshot> ReadVehicleAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        return Task.FromResult(new VehicleSnapshot(
            "DEMO-JLR-2013",
            "Jaguar Land Rover",
            "Land Rover",
            "Discovery 4",
            2013,
            "3.0 V6 diesel",
            true));
    }

    public Task<IReadOnlyList<DiagnosticCode>> ReadFaultsAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        IReadOnlyList<DiagnosticCode> faults = [];
        return Task.FromResult(faults);
    }

    public Task<MaintenanceStatus> ReadMaintenanceAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        return Task.FromResult(new MaintenanceStatus(OilLevelState.Unknown, OilFilterState.Unknown, false));
    }

    public Task<bool> ResetServiceReminderAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        return Task.FromResult(false);
    }

    private void EnsureConnected()
    {
        if (!IsConnected)
            throw new InvalidOperationException("Connect an adapter first.");
    }
}
