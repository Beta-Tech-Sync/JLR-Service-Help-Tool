using LandRoverServiceTool.Models;
using LandRoverServiceTool.Services;
using LandRoverServiceTool.Tests.TestSupport;
using Xunit;

namespace LandRoverServiceTool.Tests;

public sealed class ServiceWorkflowTests
{
    private static readonly MaintenanceStatus ReadyMaintenance = new(OilLevelState.Normal, OilFilterState.Replaced, true);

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

        await Assert.ThrowsAsync<NotSupportedException>(() => workflow.ResetServiceReminderAsync(ReadyMaintenance, true));
    }

    [Fact]
    public async Task Reset_is_blocked_when_adapter_is_not_connected()
    {
        var adapter = CreateAdapter(isConnected: false);
        var workflow = new ServiceWorkflow(adapter);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => workflow.ResetServiceReminderAsync(ReadyMaintenance, true));

        Assert.Equal("Connect an adapter before attempting a service reset.", exception.Message);
        Assert.Equal(0, adapter.ResetInvocationCount);
    }

    [Fact]
    public async Task Reset_is_blocked_when_capability_is_unsupported()
    {
        var adapter = CreateAdapter(
            supportsServiceReset: true,
            capabilities: new DiagnosticCapabilities(true, true, true, false));
        var workflow = new ServiceWorkflow(adapter);

        var exception = await Assert.ThrowsAsync<NotSupportedException>(() => workflow.ResetServiceReminderAsync(ReadyMaintenance, true));

        Assert.Equal("This adapter does not support the JLR service-reset command.", exception.Message);
        Assert.Equal(0, adapter.ResetInvocationCount);
    }

    [Fact]
    public async Task Reset_is_blocked_when_catalog_match_is_false()
    {
        var adapter = CreateAdapter();
        var workflow = new ServiceWorkflow(adapter);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => workflow.ResetServiceReminderAsync(ReadyMaintenance, false));

        Assert.Equal("Reset is blocked because this vehicle is not verified in the local catalog.", exception.Message);
        Assert.Equal(0, adapter.ResetInvocationCount);
    }

    [Fact]
    public async Task Reset_is_blocked_when_maintenance_is_not_ready()
    {
        var adapter = CreateAdapter();
        var workflow = new ServiceWorkflow(adapter);
        var maintenance = new MaintenanceStatus(OilLevelState.Unknown, OilFilterState.Replaced, true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => workflow.ResetServiceReminderAsync(maintenance, true));

        Assert.Equal("Reset is blocked until oil level is normal, the oil filter is confirmed replaced, and the service is confirmed complete.", exception.Message);
        Assert.Equal(0, adapter.ResetInvocationCount);
    }

    [Fact]
    public async Task Successful_reset_returns_true_after_verification_confirms_the_reminder_is_clear()
    {
        var adapter = CreateAdapter(
            resetResult: true,
            vehicleAfterReset: CreateVehicle(serviceReminderActive: false));
        var workflow = new ServiceWorkflow(adapter);

        var result = await workflow.ResetServiceReminderAsync(ReadyMaintenance, true);

        Assert.True(result);
        Assert.Equal(1, adapter.ResetInvocationCount);
    }

    [Fact]
    public async Task Reset_that_reports_success_but_leaves_the_reminder_active_fails_verification()
    {
        var adapter = CreateAdapter(resetResult: true);
        var workflow = new ServiceWorkflow(adapter);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => workflow.ResetServiceReminderAsync(ReadyMaintenance, true));

        Assert.Equal("The adapter reported success, but the service reminder is still active.", exception.Message);
        Assert.Equal(1, adapter.ResetInvocationCount);
    }

    [Fact]
    public async Task Failed_reset_does_not_report_success()
    {
        var adapter = CreateAdapter(resetResult: false);
        var workflow = new ServiceWorkflow(adapter);

        var result = await workflow.ResetServiceReminderAsync(ReadyMaintenance, true);

        Assert.False(result);
        Assert.Equal(1, adapter.ResetInvocationCount);
    }

    [Fact]
    public async Task Reset_honors_cancellation_before_invoking_the_adapter()
    {
        var adapter = CreateAdapter(resetResult: true);
        var workflow = new ServiceWorkflow(adapter);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => workflow.ResetServiceReminderAsync(
            ReadyMaintenance,
            true,
            cancellationTokenSource.Token));

        Assert.Equal(0, adapter.ResetInvocationCount);
    }

    [Fact]
    public async Task Capability_gate_is_authoritative_over_the_legacy_support_flag()
    {
        var adapter = CreateAdapter(
            supportsServiceReset: false,
            capabilities: new DiagnosticCapabilities(true, true, true, true),
            resetResult: true,
            vehicleAfterReset: CreateVehicle(serviceReminderActive: false));
        var workflow = new ServiceWorkflow(adapter);

        var result = await workflow.ResetServiceReminderAsync(ReadyMaintenance, true);

        Assert.True(result);
        Assert.Equal(1, adapter.ResetInvocationCount);
    }

    private static FakeDiagnosticAdapter CreateAdapter(
        bool isConnected = true,
        bool supportsServiceReset = true,
        DiagnosticCapabilities? capabilities = null,
        bool resetResult = false,
        VehicleSnapshot? vehicleBeforeReset = null,
        VehicleSnapshot? vehicleAfterReset = null,
        MaintenanceStatus? maintenance = null)
    {
        return new FakeDiagnosticAdapter
        {
            IsConnected = isConnected,
            SupportsServiceReset = supportsServiceReset,
            Capabilities = capabilities ?? new DiagnosticCapabilities(true, true, true, true),
            ResetResult = resetResult,
            VehicleBeforeReset = vehicleBeforeReset ?? CreateVehicle(serviceReminderActive: true),
            VehicleAfterReset = vehicleAfterReset,
            Maintenance = maintenance ?? ReadyMaintenance
        };
    }

    private static VehicleSnapshot CreateVehicle(bool serviceReminderActive)
    {
        return new VehicleSnapshot(
            "SALTEST1234567890",
            "Jaguar Land Rover",
            "Land Rover",
            "Discovery 4",
            2013,
            "3.0 V6 diesel",
            serviceReminderActive);
    }
}
