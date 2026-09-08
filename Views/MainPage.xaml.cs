using System.Runtime.CompilerServices;
using LandRoverServiceTool.Models;
using LandRoverServiceTool.Services;

namespace LandRoverServiceTool.Views;

public partial class MainPage : ContentPage
{
    private readonly ServiceWorkflow workflow;
    private readonly VehicleCatalog catalog;
    private MaintenanceStatus? maintenance;
    private bool vehicleCatalogMatch;

    protected override bool IsEnabledCore => base.IsEnabledCore;

    public MainPage(ServiceWorkflow workflow, VehicleCatalog catalog)
    {
        InitializeComponent();
        this.workflow = workflow;
        this.catalog = catalog;
    }

    private async void OnConnectClicked(object sender, EventArgs e)
    {
        try
        {
            await workflow.ConnectAsync();
            StatusLabel.Text = "Demo adapter connected";
            ReadButton.IsEnabled = true;
            ServiceConfirmedCheckBox.IsEnabled = true;
        }
        catch (Exception exception)
        {
            await DisplayAlertAsync("Connection failed", exception.Message, "OK");
        }
    }

    private async void OnReadClicked(object sender, EventArgs e)
    {
        var vehicle = await workflow.ReadVehicleAsync();
        var faults = await workflow.ReadFaultsAsync();
        maintenance = await workflow.ReadMaintenanceAsync();
        VehicleLabel.Text = vehicle.Description;
        VinLabel.Text = vehicle.Vin;
        ReminderLabel.Text = vehicle.ServiceReminderActive ? "Active" : "Clear";
        var catalogMatch = catalog.Find(vehicle);
        vehicleCatalogMatch = catalogMatch is not null;
        CatalogLabel.Text = catalogMatch is null
            ? "Vehicle catalog match: not found; write operations remain unavailable."
            : $"Vehicle catalog match: {catalogMatch.Brand} {catalogMatch.Model} ({catalogMatch.FirstModelYear}-{catalogMatch.LastModelYear})";
        OilLevelLabel.Text = maintenance.OilLevel.ToString();
        OilFilterLabel.Text = maintenance.OilFilter.ToString();
        UpdateResetState();
        StatusLabel.Text = faults.Count == 0 ? "No faults reported" : $"{faults.Count} fault(s) reported";
    }

    private void OnServiceConfirmedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (maintenance is not null)
            maintenance = maintenance with { ServiceWorkConfirmed = e.Value };
        UpdateResetState();
    }

    private void UpdateResetState()
    {
        ResetButton.IsEnabled = workflow.Adapter.Capabilities.ResetServiceReminder &&
                    vehicleCatalogMatch &&
                    maintenance?.IsResetReady == true;
        SafetyLabel.Text = ResetButton.IsEnabled
            ? "Maintenance checks passed. Review once more before resetting."
            : "Reset stays locked until oil level is normal, the filter is replaced, and service is confirmed.";
    }

    private async void OnResetClicked(object sender, EventArgs e)
    {
        var confirmed = await DisplayAlertAsync("Confirm service reset", "Only reset after the service has actually been completed.", "Reset", "Cancel");
        if (!confirmed)
            return;

        try
        {
            await workflow.ResetServiceReminderAsync(maintenance!, vehicleCatalogMatch);
            await DisplayAlertAsync("Complete", "The service reminder was reset.", "OK");
        }
        catch (NotSupportedException exception)
        {
            await DisplayAlertAsync("Adapter not supported", exception.Message, "OK");
        }
        catch (InvalidOperationException exception)
        {
            await DisplayAlertAsync("Reset blocked", exception.Message, "OK");
        }
    }

    public override bool Equals(object? obj)
    {
        return base.Equals(obj);
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }

    public override string? ToString()
    {
        return base.ToString();
    }

    protected override void OnPropertyChanging([CallerMemberName] string propertyName = null)
    {
        base.OnPropertyChanging(propertyName);
    }

    protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
    }

    protected override void OnParentChanging(ParentChangingEventArgs args)
    {
        base.OnParentChanging(args);
    }

    protected override void OnParentChanged()
    {
        base.OnParentChanged();
    }

    protected override void OnHandlerChanging(HandlerChangingEventArgs args)
    {
        base.OnHandlerChanging(args);
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
    }

    public override SizeRequest Measure(double widthConstraint, double heightConstraint, MeasureFlags flags = MeasureFlags.None)
    {
        return base.Measure(widthConstraint, heightConstraint, flags);
    }

    protected override void InvalidateMeasure()
    {
        base.InvalidateMeasure();
    }

    protected override void OnChildAdded(Element child)
    {
        base.OnChildAdded(child);
    }

    protected override SizeRequest OnMeasure(double widthConstraint, double heightConstraint)
    {
        return base.OnMeasure(widthConstraint, heightConstraint);
    }

    protected override void ChangeVisualState()
    {
        base.ChangeVisualState();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
    }

    protected override bool OnBackButtonPressed()
    {
        return base.OnBackButtonPressed();
    }

    protected override void OnChildMeasureInvalidated(object sender, EventArgs e)
    {
        base.OnChildMeasureInvalidated(sender, e);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }

    protected override void OnParentSet()
    {
        base.OnParentSet();
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
    }

    protected override void OnNavigatingFrom(NavigatingFromEventArgs args)
    {
        base.OnNavigatingFrom(args);
    }

    protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
    {
        base.OnNavigatedFrom(args);
    }

    public override Window GetParentWindow()
    {
        return base.GetParentWindow();
    }

    protected override LayoutConstraint ComputeConstraintForView(View view)
    {
        return base.ComputeConstraintForView(view);
    }

    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
    }

    protected override void OnChildRemoved(Element child, int oldLogicalIndex)
    {
        base.OnChildRemoved(child, oldLogicalIndex);
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
    }

    protected override Size MeasureOverride(double widthConstraint, double heightConstraint)
    {
        return base.MeasureOverride(widthConstraint, heightConstraint);
    }

    protected override void LayoutChildren(double x, double y, double width, double height)
    {
        base.LayoutChildren(x, y, width, height);
    }

    protected override Size ArrangeOverride(Rect bounds)
    {
        return base.ArrangeOverride(bounds);
    }

    protected override void InvalidateMeasureOverride()
    {
        base.InvalidateMeasureOverride();
    }
}
