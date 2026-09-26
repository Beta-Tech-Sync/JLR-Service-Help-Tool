using VehicleServiceTool.Models;

namespace VehicleServiceTool.Services;

public sealed class DemoDiagnosticAdapter : IDiagnosticAdapter
{
    public bool IsConnected { get; private set; }

    public DiagnosticCapabilities Capabilities => DiagnosticCapabilities.ReadOnly;

    public Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        IsConnected = true;
        return Task.CompletedTask;
    }

    public Task<VehicleIdentity> ReadVehicleAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();

        return Task.FromResult(new VehicleIdentity(
            VIN: "DEMO-VEHICLE-2013",
            Make: "Demo",
            Model: "Vehicle",
            Year: 2013,
            EngineType: "3.0 TDV6",
            Transmission: "Automatic",
            ServiceReminderActive: true));
    }

    public Task<IReadOnlyList<DiagnosticCode>> ReadFaultsAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();

        IReadOnlyList<DiagnosticCode> faults =
        [
            new("Service", "MAINT_001", "Routine engine oil and filter service due.", DiagnosticSeverity.Advisory)
        ];

        return Task.FromResult(faults);
    }

    public Task<MaintenanceStatus> ReadMaintenanceStatusAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();

        return Task.FromResult(new MaintenanceStatus(
            OilLevel: OilLevelStatus.Normal,
            OilFilter: ServiceEvidenceStatus.NotConfirmed,
            ServiceWorkConfirmed: false,
            LeakInspectionPassed: false,
            WasteOilHandledSafely: false,
            OldPartsRecycled: false));
    }

    public Task<bool> ResetServiceReminderAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        throw new NotSupportedException("Demo adapter supports inspection only. No service-reset write is sent.");
    }

    private void EnsureConnected()
    {
        if (!IsConnected)
            throw new InvalidOperationException("Diagnostic adapter not connected. Connect before reading live data.");
    }
}
