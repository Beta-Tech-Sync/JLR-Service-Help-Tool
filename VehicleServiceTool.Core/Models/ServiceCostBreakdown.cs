using System;
using System.Collections.Generic;
using System.Linq;

namespace VehicleServiceTool.Core.Models
{
    /// <summary>
    /// Represents the cost breakdown for a completed maintenance service.
    /// Helps consumers understand affordability and cost savings vs. dealer service.
    /// </summary>
    public class ServiceCostBreakdown
    {
        /// <summary>
        /// Individual line items for parts, labor, environmental fees, taxes.
        /// </summary>
        public List<CostLineItem> LineItems { get; set; } = new();

        /// <summary>
        /// Total cost of this DIY service.
        /// </summary>
        public decimal TotalCost => LineItems.Sum(x => x.TotalPrice);

        /// <summary>
        /// Estimated cost for professional dealer service (for comparison).
        /// Helps consumer see the savings.
        /// </summary>
        public decimal DealerEstimatedCost { get; set; }

        /// <summary>
        /// Money saved by performing this service DIY.
        /// </summary>
        public decimal SavingsVsDealer => DealerEstimatedCost - TotalCost;

        /// <summary>
        /// Whether the consumer can recoup the reader investment (for future services).
        /// Example: If RFID reader costs £50 but saves £100/service, ROI in 2-3 services.
        /// </summary>
        public decimal HardwareInvestmentROI { get; set; } // The one-time reader/adapter cost

        /// <summary>
        /// Estimate of how many services needed to break even on hardware investment.
        /// </summary>
        public int ServicesUntilBreakEven
        {
            get
            {
                if (SavingsVsDealer <= 0) return -1; // Never breaks even if DIY costs more
                return (int)Math.Ceiling(HardwareInvestmentROI / SavingsVsDealer);
            }
        }

        /// <summary>
        /// Environmental impact: liters of waste oil disposed safely.
        /// Used for carbon offset / sustainability messaging.
        /// </summary>
        public decimal WasteOilLiters { get; set; }

        /// <summary>
        /// Currency code (GBP, USD, EUR, etc.).
        /// </summary>
        public string CurrencyCode { get; set; } = "GBP";

        public override string ToString()
            => $"Total: {CurrencyCode} {TotalCost:F2} | Savings: {CurrencyCode} {SavingsVsDealer:F2} | " +
               $"Break-even: {ServicesUntilBreakEven} services";
    }

    /// <summary>
    /// A single line item in the cost breakdown.
    /// </summary>
    public class CostLineItem
    {
        /// <summary>
        /// Category of cost (Parts, Labor, Environmental Fee, Tax, etc.).
        /// </summary>
        public CostCategory Category { get; set; }

        /// <summary>
        /// Description of the line item.
        /// Example: "Genuine Mann Oil Filter HU718x", "Environmental Disposal Fee"
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Quantity of this item (1, 5 liters, etc.).
        /// </summary>
        public decimal Quantity { get; set; } = 1;

        /// <summary>
        /// Unit of measurement (piece, liter, hour, etc.).
        /// </summary>
        public string Unit { get; set; } = "piece";

        /// <summary>
        /// Price per unit.
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Total: Quantity × UnitPrice
        /// </summary>
        public decimal TotalPrice => Quantity * UnitPrice;

        /// <summary>
        /// Where this part/cost came from (RFID scanned, user input, lookup, estimate).
        /// </summary>
        public CostSourceType SourceType { get; set; }

        /// <summary>
        /// Link to the RFID part that was scanned (if applicable).
        /// </summary>
        public RFIDPart? ScannedPart { get; set; }

        /// <summary>
        /// Notes (e.g., "OEM verified via RFID", "Professional labor estimate").
        /// </summary>
        public string Notes { get; set; } = string.Empty;

        public override string ToString()
            => $"{Description}: {Quantity}{Unit} × {CurrencyCode} {UnitPrice:F2} = {CurrencyCode} {TotalPrice:F2}";

        private string CurrencyCode => "GBP"; // TODO: Fetch from parent ServiceCostBreakdown
    }

    /// <summary>
    /// Cost categories for line items.
    /// </summary>
    public enum CostCategory
    {
        /// <summary>Parts: oil filter, oil, gaskets, bolts, etc.</summary>
        Parts,

        /// <summary>DIY labor: assumed $0, but shown for comparison.</summary>
        DIYLabor,

        /// <summary>Professional labor: dealer/mechanic rate (for comparison).</summary>
        ProfessionalLabor,

        /// <summary>Environmental: waste oil disposal fee.</summary>
        EnvironmentalFee,

        /// <summary>Taxes.</summary>
        Tax,

        /// <summary>One-time hardware: OBD adapter, RFID reader (amortized or one-time purchase).</summary>
        HardwareInvestment,

        /// <summary>Other costs.</summary>
        Other
    }

    /// <summary>
    /// Source of cost data.
    /// </summary>
    public enum CostSourceType
    {
        /// <summary>RFID scanned part with embedded price data.</summary>
        RFIDScanned,

        /// <summary>User entered price manually.</summary>
        UserInput,

        /// <summary>Looked up from parts database.</summary>
        DatabaseLookup,

        /// <summary>Professional estimate or historical data.</summary>
        Estimate,

        /// <summary>Hardcoded default for demo/testing.</summary>
        Default
    }
}
