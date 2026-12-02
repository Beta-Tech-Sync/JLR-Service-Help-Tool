using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VehicleServiceTool.Core.Models;
using VehicleServiceTool.Models;

namespace VehicleServiceTool.Core.Services
{
    /// <summary>
    /// Calculates cost breakdowns for maintenance services.
    /// Provides transparency: parts cost, labor comparison (DIY vs. dealer), environmental fees, ROI on hardware.
    /// Helps consumers understand affordability and lifetime savings.
    /// </summary>
    public interface IServiceCostCalculator
    {
        /// <summary>
        /// Calculate the full cost breakdown for a completed maintenance service.
        /// Includes parts (via RFID or lookup), environmental fees, and dealer comparison.
        /// </summary>
        /// <param name="certificate">The completed maintenance certificate with parts and details.</param>
        /// <returns>Detailed cost breakdown with savings analysis and ROI.</returns>
        Task<ServiceCostBreakdown> CalculateCostBreakdownAsync(MaintenanceCertificate certificate);

        // ========== Parts & Component Pricing ==========

        /// <summary>
        /// Get price for a specific part.
        /// Priority: RFID scanned part (has embedded price) → database lookup → estimate.
        /// </summary>
        /// <param name="part">The RFID part that was scanned (embedded price if available).</param>
        /// <returns>Price in GBP (or base currency). Null if not found.</returns>
        Task<decimal?> GetPartPriceAsync(RFIDPart part);

        /// <summary>
        /// Look up part price by part number.
        /// Queries supplier database (or static lookup table).
        /// </summary>
        /// <param name="partNumber">OEM part number (e.g., "HU718x").</param>
        /// <returns>Price if found, null if unknown.</returns>
        Task<decimal?> LookupPartPriceAsync(string partNumber);

        /// <summary>
        /// Get price for bulk consumables (oil, coolant, etc.).
        /// </summary>
        /// <param name="productName">Product name and quantity (e.g., "Castrol 5W40 5L").</param>
        /// <returns>Price per unit or total cost.</returns>
        Task<decimal?> GetConsumablePriceAsync(string productName);

        // ========== Dealer Estimates ==========

        /// <summary>
        /// Get estimated professional dealer cost for this service.
        /// Based on vehicle type, make, model, and labor rates.
        /// </summary>
        /// <param name="vehicle">The vehicle being serviced.</param>
        /// <param name="maintenanceType">Type of service (oil & filter, filter only, etc.).</param>
        /// <returns>Estimated dealer cost (parts + labor + markup).</returns>
        Task<decimal> GetDealerEstimateAsync(VehicleIdentity vehicle, string maintenanceType);

        // ========== Environmental & Regulatory Costs ==========

        /// <summary>
        /// Get waste oil disposal fee.
        /// Varies by location and volume.
        /// </summary>
        /// <param name="wasteOilLiters">Volume of waste oil to be disposed.</param>
        /// <param name="locationCode">Location code for local fees (e.g., "GB-ENG", "US-CA").</param>
        /// <returns>Disposal fee in GBP (or base currency).</returns>
        Task<decimal> GetWasteOilDisposalFeeAsync(decimal wasteOilLiters, string locationCode = "GB-ENG");

        /// <summary>
        /// Get tax (VAT/Sales Tax) for this service in a specific location.
        /// </summary>
        /// <param name="subtotal">Subtotal before tax.</param>
        /// <param name="locationCode">Location code (e.g., "GB", "US-CA").</param>
        /// <returns>Tax amount.</returns>
        Task<decimal> GetTaxAsync(decimal subtotal, string locationCode = "GB");

        // ========== ROI & Savings Analysis ==========

        /// <summary>
        /// Calculate return on investment for the hardware (OBD adapter + RFID reader).
        /// Shows how many services are needed to break even on initial hardware cost.
        /// </summary>
        /// <param name="hardwareCost">One-time cost of OBD adapter + RFID reader (e.g., GBP 85).</param>
        /// <param name="savingsPerService">Money saved per service vs. dealer (e.g., GBP 186).</param>
        /// <returns>Number of services until hardware investment is recouped.</returns>
        decimal CalculateBreakEvenServices(decimal hardwareCost, decimal savingsPerService);

        /// <summary>
        /// Estimate total savings over a vehicle's lifetime (N services).
        /// Assumes user will perform maintenance multiple times.
        /// </summary>
        /// <param name="savingsPerService">Money saved vs. dealer per service.</param>
        /// <param name="estimatedServicesPerYear">Default: 1 per year (annual oil service).</param>
        /// <param name="yearsOfOwnership">Default: 5 years.</param>
        /// <returns>Total estimated savings over the ownership period.</returns>
        decimal EstimateLifetimeSavings(decimal savingsPerService, int estimatedServicesPerYear = 1, int yearsOfOwnership = 5);

        // ========== Carbon & Sustainability Impact ==========

        /// <summary>
        /// Calculate environmental impact of this maintenance.
        /// Tracks waste oil disposal and sustainability benefits.
        /// </summary>
        /// <param name="wasteOilLiters">Volume of waste oil properly recycled.</param>
        /// <returns>Carbon offset equivalent (kg CO2 saved, trees planted, etc.).</returns>
        Task<EnvironmentalImpact> CalculateEnvironmentalImpactAsync(decimal wasteOilLiters);
    }

    /// <summary>
    /// Environmental impact metrics.
    /// </summary>
    public class EnvironmentalImpact
    {
        /// <summary>
        /// CO2 equivalent saved by recycling this waste oil instead of landfilling.
        /// Typical: 5-10 kg CO2 per liter of oil properly recycled.
        /// </summary>
        public decimal CO2SavedKg { get; set; }

        /// <summary>
        /// Equivalent to planting this many trees (rough estimate).
        /// Average tree absorbs ~20 kg CO2 over lifetime.
        /// </summary>
        public decimal TreesEquivalent => CO2SavedKg / 20;

        /// <summary>
        /// Miles of driving with zero emissions equivalent.
        /// Average car emits ~200g CO2/km.
        /// </summary>
        public decimal ZeroEmissionMilesEquivalent => CO2SavedKg / 0.2m * 1.60934m;

        /// <summary>
        /// Free-text summary for consumer display.
        /// Example: "Your waste oil disposal saved ~20 kg CO2, equivalent to planting 1 tree."
        /// </summary>
        public string ConsumerFriendlySummary { get; set; } = string.Empty;

        public override string ToString()
            => $"CO2 Saved: {CO2SavedKg:F1} kg | Trees: {TreesEquivalent:F1} | Zero-emission miles: {ZeroEmissionMilesEquivalent:F0}";
    }
}
