using System.Diagnostics.CodeAnalysis;

namespace VehicleServiceTool
{
    public partial class App : Application
    {
        [SuppressMessage("Interoperability", "CA1416:Validate platform compatibility",
            Justification = "MAUI Application.MainPage is cross-platform in this app; analyzer false positive.")]
        public App()
        {
            InitializeComponent();
#pragma warning disable CS0618 // Type or member is obsolete
            MainPage = new AppShell();
#pragma warning restore CS0618 // Type or member is obsolete
        }
    }
}
