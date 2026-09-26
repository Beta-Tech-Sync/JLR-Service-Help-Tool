using VehicleServiceTool.Models;

namespace VehicleServiceTool.Services;

public sealed class ServiceWorkflow(IDiagnosticAdapter adapter)
{
    public IDiagnosticAdapter Adapter => adapter;

    public Task ConnectAsync(CancellationToken cancellationToken = default) =>
        adapter.IsConnected
            ? Task.CompletedTask
            : adapter.ConnectAsync(cancellationToken);

    public async Task<VehicleIdentity> ReadVehicleAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        EnsureCapability(adapter.Capabilities.ReadVehicleIdentity, "This diagnostic adapter cannot read vehicle identity.");
        return await adapter.ReadVehicleAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DiagnosticCode>> ReadFaultsAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        EnsureCapability(adapter.Capabilities.ReadServiceCodes, "This diagnostic adapter cannot read service or fault information.");
        return await adapter.ReadFaultsAsync(cancellationToken);
    }

    public async Task<MaintenanceStatus> ReadMaintenanceAsync(CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        EnsureCapability(adapter.Capabilities.ReadMaintenanceData, "This diagnostic adapter cannot read maintenance status.");
        return await adapter.ReadMaintenanceStatusAsync(cancellationToken);
    }

    public ServiceInsightReport BuildServiceInsight(MaintenanceStatus maintenance, bool vehicleCatalogMatch)
    {
        var safetySummary = maintenance.OilLevel switch
        {
            OilLevelStatus.Low => "Safety hold: oil level is low. Top up or correct the service before any reset.",
            OilLevelStatus.High => "Safety hold: oil level is high. Resolve the level issue before any reset.",
            OilLevelStatus.Unknown => "Safety hold: the oil level could not be verified. Inspect again before proceeding.",
            _ when maintenance.OilFilter != ServiceEvidenceStatus.Confirmed => "Safety hold: confirm the oil filter replacement before resetting the reminder.",
            _ when !maintenance.LeakInspectionPassed => "Safety hold: complete a post-service leak inspection before resetting the reminder.",
            _ => "Safety ready: oil level is normal, the filter is confirmed, and the leak inspection passed."
        };

        var budgetSummary = !vehicleCatalogMatch
            ? "Budget protection: keep writes locked until the vehicle match is verified to avoid the wrong procedure."
            : maintenance.IsResetReady
                ? "Budget protected: the verified checklist lowers the chance of repeat labour, wasted oil, and a second diagnostic visit while helping the owner keep today's vehicle reliable long enough to save toward a cleaner upgrade."
                : "Budget warning: resetting early can hide incomplete service work and lead to duplicate labour, avoidable parts spend, and more debt pressure when the goal is to stretch current transport safely.";

        var environmentalSummary = !maintenance.WasteOilHandledSafely
            ? "Greenhouse-gas and contamination warning: contain and route waste oil for recycling before reset."
            : !maintenance.OldPartsRecycled
                ? "Environmental follow-up: recycle the used filter and packaging to reduce avoidable waste while extending the useful life of the current vehicle responsibly."
                : "Environmental ready: waste oil handling and parts recycling have been recorded so the current vehicle can stay serviceable without pushing unnecessary replacement demand.";

        var auditSummary = string.Join(Environment.NewLine, new[]
        {
            $"Oil level: {maintenance.OilLevel}",
            $"Oil filter evidence: {maintenance.OilFilter}",
            $"Leak inspection: {(maintenance.LeakInspectionPassed ? "Passed" : "Outstanding")}",
            $"Waste oil handling: {(maintenance.WasteOilHandledSafely ? "Confirmed" : "Outstanding")}",
            $"Parts recycling: {(maintenance.OldPartsRecycled ? "Confirmed" : "Outstanding")}",
            $"Service completion: {(maintenance.ServiceWorkConfirmed ? "Confirmed" : "Outstanding")}",
            $"Catalog verification: {(vehicleCatalogMatch ? "Verified" : "Not verified")}",
            $"Adapter write support: {(adapter.Capabilities.ResetServiceCodes ? "Supported" : "Read-only")}"
        });

        var resetRecommended = vehicleCatalogMatch &&
            adapter.Capabilities.ResetServiceCodes &&
            maintenance.IsResetReady;

        var recommendedAction = !vehicleCatalogMatch
            ? "Inspect the VIN and confirm the vehicle is in the verified catalog before any reset."
            : !maintenance.IsResetReady
                ? "Complete the remaining checklist items, then inspect the vehicle once more before resetting so maintenance savings are real, safe, and worth carrying forward toward the next vehicle."
                : adapter.Capabilities.ResetServiceCodes
                    ? "Connect a verified write-capable adapter and proceed with confirm -> execute -> verify, using the reset only as the final step after proven maintenance."
                    : "Checklist is complete, but the connected adapter is intentionally read-only and will not write to the vehicle.";

        return new ServiceInsightReport(
            SafetySummary: safetySummary,
            BudgetSummary: budgetSummary,
            EnvironmentalSummary: environmentalSummary,
            AuditSummary: auditSummary,
            RecommendedAction: recommendedAction,
            ResetRecommended: resetRecommended);
    }

    public async Task<bool> ResetServiceReminderAsync(
        MaintenanceStatus maintenance,
        bool vehicleCatalogMatch,
        CancellationToken cancellationToken = default)
    {
        EnsureConnected();
        EnsureCapability(adapter.Capabilities.ResetServiceCodes, "This diagnostic adapter does not support service reminder reset.");

        if (!vehicleCatalogMatch)
            throw new InvalidOperationException("Reset blocked because the scanned vehicle is not in the verified catalog.");

        if (!maintenance.IsResetReady)
        {
            throw new InvalidOperationException(
                "Reset blocked until oil level is normal, oil filter replacement is confirmed, leak inspection passes, service work is confirmed, and waste oil handling is recorded.");
        }

        return await adapter.ResetServiceReminderAsync(cancellationToken);
    }

    private void EnsureConnected()
    {
        if (!adapter.IsConnected)
            throw new InvalidOperationException("Diagnostic adapter not connected. Connect before running the service workflow.");
    }

    private static void EnsureCapability(bool supported, string message)
    {
        if (!supported)
            throw new NotSupportedException(message);
    }
}
