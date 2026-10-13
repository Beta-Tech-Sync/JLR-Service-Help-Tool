using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using VehicleServiceTool.Models;
using VehicleServiceTool.Services;

namespace VehicleServiceTool.Tests;

[TestClass]
public sealed class ServiceWorkflowTests
{
    [DataTestMethod]
    [DataRow("Discovery 4", "3.0 TDV6")]
    [DataRow("Range Rover Sport", "5.0 V8")]
    public void Vehicle_catalog_matches_supported_profiles_without_showing_manufacturer(
        string model,
        string engineType)
    {
        var vehicle = new VehicleIdentity(
            VIN: "SALAA2V68GA123456",
            Make: "Land Rover",
            Model: model,
            Year: 2013,
            EngineType: engineType,
            Transmission: "Automatic");

        var supported = new VehicleCatalog().Find(vehicle);

        Assert.IsNotNull(supported);
        Assert.IsFalse(vehicle.DisplayName.Contains(vehicle.Make, StringComparison.OrdinalIgnoreCase));
    }

    [TestMethod]
    public void Vehicle_catalog_rejects_unverified_engine_family()
    {
        var vehicle = new VehicleIdentity(
            VIN: "SALAA2V68GA123456",
            Make: "Land Rover",
            Model: "Discovery 4",
            Year: 2013,
            EngineType: "Unknown",
            Transmission: "Automatic");

        Assert.IsNull(new VehicleCatalog().Find(vehicle));
    }

    [TestMethod]
    public void Vehicle_catalog_rejects_unknown_model_year()
    {
        var vehicle = new VehicleIdentity(
            VIN: "SALAA2V68GA123456",
            Make: "Land Rover",
            Model: "Discovery 4",
            Year: null,
            EngineType: "3.0 TDV6",
            Transmission: "Automatic");

        Assert.IsNull(new VehicleCatalog().Find(vehicle));
    }

    [TestMethod]
    public async Task Demo_adapter_throws_on_reset_without_capability()
    {
        var workflow = new ServiceWorkflow(new DemoDiagnosticAdapter());
        await workflow.ConnectAsync();

        var maintenance = new MaintenanceStatus(
            OilLevel: OilLevelStatus.Normal,
            OilFilter: ServiceEvidenceStatus.Confirmed,
            ServiceWorkConfirmed: true,
            LeakInspectionPassed: true,
            WasteOilHandledSafely: true,
            OldPartsRecycled: true);

        await Assert.ThrowsExceptionAsync<NotSupportedException>(() =>
            workflow.ResetServiceReminderAsync(maintenance, vehicleCatalogMatch: true));
    }

    [TestMethod]
    public async Task Reset_is_blocked_until_consumer_safety_checks_are_complete()
    {
        var workflow = new ServiceWorkflow(new WritableAdapter());
        await workflow.ConnectAsync();

        var incompleteMaintenance = new MaintenanceStatus(
            OilLevel: OilLevelStatus.Normal,
            OilFilter: ServiceEvidenceStatus.NotConfirmed,
            ServiceWorkConfirmed: true,
            LeakInspectionPassed: true,
            WasteOilHandledSafely: true,
            OldPartsRecycled: false);

        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() =>
            workflow.ResetServiceReminderAsync(incompleteMaintenance, vehicleCatalogMatch: true));
    }

    [TestMethod]
    public void Insight_report_balances_safety_budget_and_environmental_guidance()
    {
        var workflow = new ServiceWorkflow(new WritableAdapter());
        var maintenance = new MaintenanceStatus(
            OilLevel: OilLevelStatus.Normal,
            OilFilter: ServiceEvidenceStatus.NotConfirmed,
            ServiceWorkConfirmed: false,
            LeakInspectionPassed: false,
            WasteOilHandledSafely: false,
            OldPartsRecycled: false);

        var insight = workflow.BuildServiceInsight(maintenance, vehicleCatalogMatch: false);

        Assert.IsTrue(insight.SafetySummary.Contains("Safety hold", StringComparison.Ordinal));
        Assert.IsTrue(insight.BudgetSummary.Contains("Budget", StringComparison.Ordinal));
        Assert.IsTrue(insight.EnvironmentalSummary.Contains("warning", StringComparison.OrdinalIgnoreCase));
        Assert.IsFalse(insight.ResetRecommended);
    }

    private sealed class WritableAdapter : IDiagnosticAdapter
    {
        public bool IsConnected { get; private set; }

        public DiagnosticCapabilities Capabilities => DiagnosticCapabilities.FullAccess;

        public Task ConnectAsync(CancellationToken cancellationToken = default)
        {
            IsConnected = true;
            return Task.CompletedTask;
        }

        public Task<VehicleIdentity> ReadVehicleAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new VehicleIdentity("SALAA2V68GA123456", "Land Rover", "Discovery 4", 2013, "3.0 TDV6", "Automatic"));

        public Task<IReadOnlyList<DiagnosticCode>> ReadFaultsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<DiagnosticCode>>([]);

        public Task<MaintenanceStatus> ReadMaintenanceStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new MaintenanceStatus(
                OilLevelStatus.Normal,
                ServiceEvidenceStatus.Confirmed,
                ServiceWorkConfirmed: true,
                LeakInspectionPassed: true,
                WasteOilHandledSafely: true,
                OldPartsRecycled: true));

        public Task<bool> ResetServiceReminderAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
    }
}
