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
            VIN: "DEMO-DLC-2013",
            Make: "Universal Motors",
            Model: "Demo Vehicle",
            Year: 2013,
            EngineType: "3.0L",
            Transmission: "Automatic"));
    }

    public Task<IReadOnlyList<ServiceCode>> ReadActiveServiceCodesAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        IReadOnlyList<ServiceCode> codes = new[]
        {
            new ServiceCode("Maintenance", "MAINT_001", "Regular Service Due", ServiceCodeType.Maintenance),
            new ServiceCode("Inspection", "INSP_001", "Brake Inspection Due", ServiceCodeType.Inspection)
        };
        return Task.FromResult(codes);
    }

    public Task<IReadOnlyList<MaintenanceRecord>> ReadMaintenanceHistoryAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        IReadOnlyList<MaintenanceRecord> history = new[]
        {
            new MaintenanceRecord(MaintenanceType.OilChange, false, null, null),
            new MaintenanceRecord(MaintenanceType.FilterReplacement, false, null, null),
            new MaintenanceRecord(MaintenanceType.Inspection, false, null, null)
        };
        return Task.FromResult(history);
    }

    public Task<bool> ResetServiceCodesAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        throw new NotSupportedException("Demo adapter supports read-only operations. Use a real diagnostic adapter for service code reset.");
    }

    private void EnsureConnected()
    {
        if (!IsConnected)
            throw new InvalidOperationException("Diagnostic adapter not connected. Call ConnectAsync first.");
    }
}
