using System;
using System.Collections.Generic;
using System.Linq;
using VehicleServiceTool.Models;

namespace VehicleServiceTool.Core.Models
{
    /// <summary>
    /// Final tamper-proof record of a completed maintenance service.
    /// Includes vehicle state before/after, verified parts, and service reset permission.
    /// Issued only when all safety gates pass.
    /// </summary>
    public class MaintenanceCertificate
    {
        /// <summary>
        /// Unique certificate ID (GUID format) for this service record.
        /// Used in QR codes and audit trails. Never changes.
        /// </summary>
        public string CertificateId { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// UTC timestamp when this certificate was generated.
        /// Audit trail: proves when the service occurred.
        /// </summary>
        public DateTime IssuedDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// The vehicle this service was performed on.
        /// Includes VIN, year, model, engine type (if readable from OBD).
        /// </summary>
        public VehicleIdentity? Vehicle { get; set; }

        /// <summary>
        /// Type of maintenance (e.g., "Oil & Filter Service", "Filter Only").
        /// </summary>
        public string MaintenanceType { get; set; } = "Scheduled Maintenance";

        /// <summary>
        /// Vehicle health BEFORE the service.
        /// Baseline for comparison.
        /// </summary>
        public OBDDiagnostics? PreServiceDiagnostics { get; set; }

        /// <summary>
        /// Vehicle health AFTER the service.
        /// Should show improvements or at least no new faults.
        /// </summary>
        public OBDDiagnostics? PostServiceDiagnostics { get; set; }

        /// <summary>
        /// All parts verified as genuine OEM during this service.
        /// Includes oil filter, sump bolt, gaskets, oil, etc.
        /// </summary>
        public List<RFIDPart> VerifiedParts { get; set; } = new();

        /// <summary>
        /// The complete workflow steps performed.
        /// Ordered by step number; includes all verification details.
        /// </summary>
        public List<MaintenanceStepRecord> CompletedSteps { get; set; } = new();

        /// <summary>
        /// Post-service oil level is in normal operating range.
        /// Safety gate: must be true to issue certificate.
        /// </summary>
        public bool OilLevelNormal { get; set; }

        /// <summary>
        /// Post-service oil pressure is in normal range.
        /// Safety gate: must be true to reset service light.
        /// </summary>
        public bool OilPressureNormal { get; set; }

        /// <summary>
        /// No active fault codes post-service.
        /// Safety gate: old codes cleared, no new codes introduced.
        /// </summary>
        public bool NoActiveDTCs { get; set; }

        /// <summary>
        /// No oil leaks detected post-service (visual inspection).
        /// Safety gate: user confirms via UI workflow.
        /// </summary>
        public bool NoLeaksDetected { get; set; }

        /// <summary>
        /// Waste oil was handled safely (environmental compliance).
        /// Safety gate: user confirms disposal method (recycling center, etc.).
        /// </summary>
        public bool WasteOilHandledSafely { get; set; }

        /// <summary>
        /// QR code data encoded with certificate ID, vehicle VIN, service date.
        /// Scannable for future reference or warranty verification.
        /// </summary>
        public string QRCodeData { get; set; } = string.Empty;

        /// <summary>
        /// Digital signature from the user confirming they performed this service.
        /// Could be timestamp token, biometric hash, etc.
        /// </summary>
        public string? UserSignature { get; set; }

        /// <summary>
        /// Check if all safety gates pass (certificate is valid).
        /// </summary>
        public bool AllSafetyGatesPassed =>
            OilLevelNormal &&
            OilPressureNormal &&
            NoActiveDTCs &&
            NoLeaksDetected &&
            WasteOilHandledSafely;

        /// <summary>
        /// Service reset permission based on post-service state.
        /// </summary>
        public ServiceResetPermission ResetPermission
        {
            get
            {
                if (!AllSafetyGatesPassed)
                    return ServiceResetPermission.Blocked;

                if (PostServiceDiagnostics?.HealthStatus is DiagnosticHealthStatus.Warning or DiagnosticHealthStatus.Fault)
                    return ServiceResetPermission.Review;

                return ServiceResetPermission.Approved;
            }
        }

        /// <summary>
        /// Summary of service for consumer display.
        /// </summary>
        public ServiceInsightReport? Summary { get; set; }

        /// <summary>
        /// Cost breakdown: parts, labor, environmental fees, dealer comparison, ROI on hardware.
        /// </summary>
        public ServiceCostBreakdown? CostBreakdown { get; set; }

        public override string ToString()
            => $"Certificate {CertificateId} | {Vehicle?.DisplayName ?? "Unknown"} | {IssuedDate:G} | " +
               $"Parts: {VerifiedParts.Count} | Gates: {(AllSafetyGatesPassed ? "✓ PASS" : "✗ FAIL")} | " +
               $"Cost: {CostBreakdown?.TotalCost:F2} (Savings: {CostBreakdown?.SavingsVsDealer:F2})";
    }

    /// <summary>
    /// Permission to reset service light after maintenance.
    /// </summary>
    public enum ServiceResetPermission
    {
        /// <summary>All safety gates passed; service light reset is safe and allowed.</summary>
        Approved,

        /// <summary>Safety gates passed but post-service diagnostics warrant review before reset.</summary>
        Review,

        /// <summary>Safety gates failed; service light reset is blocked.</summary>
        Blocked
    }
}
