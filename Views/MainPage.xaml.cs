using VehicleServiceTool.Models;
using VehicleServiceTool.Services;

namespace VehicleServiceTool.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly ServiceWorkflow workflow;
        private readonly VehicleCatalog catalog;
        private MaintenanceStatus? maintenance;
        private bool vehicleCatalogMatch;

        public MainPage()
            : this(ResolveRequiredService<ServiceWorkflow>(), ResolveRequiredService<VehicleCatalog>())
        {
        }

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
                StatusLabel.Text = "Adapter connected. Inspect the vehicle before confirming any work.";
                ReadButton.IsEnabled = true;
            }
            catch (Exception exception)
            {
                await DisplayAlertAsync("Connection failed", exception.Message, "OK");
            }
        }

        [Obsolete]
        private async void OnReadClicked(object sender, EventArgs e)
        {
            try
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
                    : $"Vehicle catalog profile matched ({catalogMatch.FirstModelYear}-{catalogMatch.LastModelYear}); this does not confirm live diagnostic support.";

                OilLevelLabel.Text = maintenance.OilLevel.ToString();
                SetChecklistState(maintenance);
                RefreshInsight();

                StatusLabel.Text = faults.Count == 0
                    ? "No active service codes reported."
                    : $"{faults.Count} service or advisory code(s) reported.";
            }
            catch (Exception exception) when (exception is InvalidOperationException or NotSupportedException)
            {
                await DisplayAlert("Inspection failed", exception.Message, "OK");
            }
        }

        private void OnServiceConfirmedChanged(object sender, CheckedChangedEventArgs e)
        {
            UpdateChecklistState();
        }

        private void OnChecklistChanged(object sender, CheckedChangedEventArgs e)
        {
            UpdateChecklistState();
        }

        [Obsolete]
        private async void OnResetClicked(object sender, EventArgs e)
        {
            if (maintenance is null)
                return;

            var confirmed = await DisplayAlert(
                "Confirm service reset",
                "Only reset after the service has actually been completed and verified.",
                "Reset",
                "Cancel");

            if (!confirmed)
                return;

            try
            {
                await workflow.ResetServiceReminderAsync(maintenance, vehicleCatalogMatch);
                await DisplayAlert("Complete", "The service reminder was reset.", "OK");
            }
            catch (Exception exception) when (exception is NotSupportedException or InvalidOperationException)
            {
                await DisplayAlert("Reset blocked", exception.Message, "OK");
            }
        }

        private void SetChecklistState(MaintenanceStatus status)
        {
            OilLevelLabel.Text = status.OilLevel.ToString();
            OilFilterLabel.Text = status.OilFilter.ToString();

            OilFilterConfirmedCheckBox.IsEnabled = true;
            LeakInspectionCheckBox.IsEnabled = true;
            WasteOilCheckBox.IsEnabled = true;
            RecyclingCheckBox.IsEnabled = true;
            ServiceConfirmedCheckBox.IsEnabled = true;

            OilFilterConfirmedCheckBox.IsChecked = status.OilFilter == ServiceEvidenceStatus.Confirmed;
            LeakInspectionCheckBox.IsChecked = status.LeakInspectionPassed;
            WasteOilCheckBox.IsChecked = status.WasteOilHandledSafely;
            RecyclingCheckBox.IsChecked = status.OldPartsRecycled;
            ServiceConfirmedCheckBox.IsChecked = status.ServiceWorkConfirmed;
        }

        private void UpdateChecklistState()
        {
            if (maintenance is null)
                return;

            maintenance = maintenance with
            {
                OilFilter = OilFilterConfirmedCheckBox.IsChecked
                    ? ServiceEvidenceStatus.Confirmed
                    : ServiceEvidenceStatus.NotConfirmed,
                LeakInspectionPassed = LeakInspectionCheckBox.IsChecked,
                WasteOilHandledSafely = WasteOilCheckBox.IsChecked,
                OldPartsRecycled = RecyclingCheckBox.IsChecked,
                ServiceWorkConfirmed = ServiceConfirmedCheckBox.IsChecked
            };

            OilFilterLabel.Text = maintenance.OilFilter.ToString();
            RefreshInsight();
        }

        private void RefreshInsight()
        {
            if (maintenance is null)
            {
                ResetButton.IsEnabled = false;
                return;
            }

            var insight = workflow.BuildServiceInsight(maintenance, vehicleCatalogMatch);
            SafetyLabel.Text = insight.SafetySummary;
            BudgetLabel.Text = insight.BudgetSummary;
            EnvironmentalLabel.Text = insight.EnvironmentalSummary;
            AuditLabel.Text = insight.AuditSummary;
            RecommendationLabel.Text = insight.RecommendedAction;
            ResetButton.IsEnabled = insight.ResetRecommended;
        }

        private static T ResolveRequiredService<T>() where T : notnull
        {
            var services = IPlatformApplication.Current?.Services;
            if (services is null)
                throw new InvalidOperationException("Application services are not available.");

            return services.GetRequiredService<T>();
        }
    }
}
