using LandRoverServiceTool.Models;
using LandRoverServiceTool.Services;

namespace LandRoverServiceTool.Tests.TestSupport;

public sealed class FakeDiagnosticAdapter : IDiagnosticAdapter
{
    private static readonly VehicleSnapshot DefaultVehicle = new(
        "SALTEST1234567890",
        "Jaguar Land Rover",
        "Land Rover",
        "Discovery 4",
        2013,
        "3.0 V6 diesel",
        true);

    public bool IsConnected { get; set; }
    public bool SupportsServiceReset { get; init; }
    public DiagnosticCapabilities Capabilities { get; init; } = DiagnosticCapabilities.None;
    public bool ConnectSucceeds { get; init; } = true;
    public VehicleSnapshot VehicleBeforeReset { get; init; } = DefaultVehicle;
    public VehicleSnapshot? VehicleAfterReset { get; init; }
    public IReadOnlyList<DiagnosticCode> Faults { get; init; } = [];
    public MaintenanceStatus Maintenance { get; init; } = new(OilLevelState.Unknown, OilFilterState.Unknown, false);
    public bool ResetResult { get; init; }
    public int ResetInvocationCount { get; private set; }

    public Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!ConnectSucceeds)
            throw new InvalidOperationException("Unable to connect to the diagnostic adapter.");

        IsConnected = true;
        return Task.CompletedTask;
    }

    public Task<VehicleSnapshot> ReadVehicleAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        EnsureConnected();

        var vehicle = ResetInvocationCount > 0 && VehicleAfterReset is not null
            ? VehicleAfterReset
            : VehicleBeforeReset;

        return Task.FromResult(vehicle);
    }

    public Task<IReadOnlyList<DiagnosticCode>> ReadFaultsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        EnsureConnected();
        return Task.FromResult(Faults);
    }

    public Task<MaintenanceStatus> ReadMaintenanceAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        EnsureConnected();
        return Task.FromResult(Maintenance);
    }

    public Task<bool> ResetServiceReminderAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        EnsureConnected();

        ResetInvocationCount++;
        return Task.FromResult(ResetResult);
    }

    private void EnsureConnected()
    {
        if (!IsConnected)
            throw new InvalidOperationException("Connect an adapter first.");
    }
}
