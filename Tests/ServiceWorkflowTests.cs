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
    {
        var vehicle = new VehicleIdentity(
            VIN: "DEMO-DLC-2013",
            Make: "Universal Motors",
            Model: "Demo Vehicle",
            Year: 2013,
            EngineType: "3.0L",
            Transmission: "Automatic");

        var matrix = new VehicleSupportMatrix();
        var supported = matrix.IsVehicleSupported(vehicle);

        Assert.IsTrue(supported);
    }

    [TestMethod]
    public async Task Demo_adapter_throws_on_reset_without_capability()
    {
        var workflow = new ServiceResetWorkflow(new DemoDiagnosticAdapter());
        await workflow.ConnectAsync();

        var maintenance = new[]
        {
            new MaintenanceRecord(MaintenanceType.OilChange, true, DateTime.Now, "Oil changed"),
            new MaintenanceRecord(MaintenanceType.FilterReplacement, true, DateTime.Now, "Filter replaced")
        };

        await Assert.ThrowsExceptionAsync<NotSupportedException>(() =>
            workflow.ResetServiceCodesAsync(maintenance, disclaimerAccepted: true));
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
