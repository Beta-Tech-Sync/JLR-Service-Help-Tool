using LandRoverServiceTool.Services;
using LandRoverServiceTool.Models;
using Xunit;
using System.Threading.Tasks;

namespace LandRoverServiceTool.Tests;

public sealed class ServiceWorkflowTests
{
    [Fact]
    public void Catalog_matches_the_demo_vehicle_without_manual_selection()
    {
        var vehicle = new VehicleSnapshot("SALDEMO", "Jaguar Land Rover", "Land Rover", "Discovery 4", 2013, "3.0 V6 diesel", true);

        var match = new VehicleCatalog().Find(vehicle);

        Assert.NotNull(match);
        Assert.Equal("Discovery 4", match.Model);
    }

    [Fact]
    public async Task Demo_adapter_refuses_service_reset()
    {
        var workflow = new ServiceWorkflow(new DemoDiagnosticAdapter());
        await workflow.ConnectAsync();

        await Assert.ThrowsAsync<NotSupportedException>(() => workflow.ResetServiceReminderAsync(new MaintenanceStatus(OilLevelState.Normal, OilFilterState.Replaced, true), true));
    }
}
