<<<<<<< HEAD
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using VehicleServiceTool.Models;
using VehicleServiceTool.Services;

namespace VehicleServiceTool.Tests;

[TestClass]
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public sealed class ServiceResetWorkflowTests : IServiceResetWorkflowTests
{
    [TestMethod]
    public void Vehicle_support_matrix_identifies_supported_vehicles()
=======
using VehicleServiceTool.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VehicleServiceTool.Services;
using Xunit;

namespace VehicleServiceTool.Tests;

public sealed class ServiceWorkflowTests
{
    [Theory]
    [InlineData("Discovery 4", "3.0 TDV6")]
    [InlineData("Range Rover Sport", "5.0 V8")]
    public void Vehicle_catalog_matches_v6_and_v8_profiles_without_showing_manufacturer(
        string model,
        string engineType)
>>>>>>> 5cdc0fa41f38945e02c86c890e0e13d80697b204
    {
        var vehicle = new VehicleIdentity(
            VIN: "SALAA2V68GA123456",
            Make: "Land Rover",
            Model: model,
            Year: 2013,
            EngineType: engineType,
            Transmission: "Automatic");

        var catalog = new VehicleCatalog();
        var supported = catalog.Find(vehicle);

<<<<<<< HEAD
        Assert.IsTrue(supported);
=======
        Assert.NotNull(supported);
        Assert.DoesNotContain(vehicle.Make, vehicle.DisplayName, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Vehicle_catalog_rejects_unverified_engine_family()
    {
        var vehicle = new VehicleIdentity(
            VIN: "SALAA2V68GA123456",
            Make: "Land Rover",
            Model: "Discovery 4",
            Year: 2013,
            EngineType: "Unknown",
            Transmission: "Automatic");

        Assert.Null(new VehicleCatalog().Find(vehicle));
    }

    [Fact]
    public void Vehicle_catalog_rejects_unknown_model_year()
    {
        var vehicle = new VehicleIdentity(
            VIN: "SALAA2V68GA123456",
            Make: "Land Rover",
            Model: "Discovery 4",
            Year: null,
            EngineType: "3.0 TDV6",
            Transmission: "Automatic");

        Assert.Null(new VehicleCatalog().Find(vehicle));
>>>>>>> 5cdc0fa41f38945e02c86c890e0e13d80697b204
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

<<<<<<< HEAD
        await Assert.ThrowsExceptionAsync<NotSupportedException>(() =>
            workflow.ResetServiceCodesAsync(maintenance, disclaimerAccepted: true));
=======
        await Assert.ThrowsAsync<NotSupportedException>(() => 
            workflow.ResetServiceReminderAsync(maintenance, vehicleCatalogMatch: true));
    }

    [Fact]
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

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            workflow.ResetServiceReminderAsync(incompleteMaintenance, vehicleCatalogMatch: true));
    }

    [Fact]
    public void Insight_report_balances_safety_budget_and_greenhouse_gases()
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

        Assert.Contains("Safety hold", insight.SafetySummary);
        Assert.Contains("Budget", insight.BudgetSummary);
        Assert.Contains("Greenhouse-gas", insight.EnvironmentalSummary);
        Assert.False(insight.ResetRecommended);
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
>>>>>>> 5cdc0fa41f38945e02c86c890e0e13d80697b204
    }

    private string GetDebuggerDisplay()
    {
        return NewMethod();

        string NewMethod()
        {
            return ToString();
        }
    }
}
