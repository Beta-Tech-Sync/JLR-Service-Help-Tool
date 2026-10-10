using System;
using System.Collections.Generic;

namespace VehicleServiceTool.Core.Models
{
    /// <summary>
    /// Represents OBD-II diagnostic data read from the vehicle.
    /// Used as a tamper-proof baseline and verification point during maintenance.
    /// </summary>
    public class OBDDiagnostics
    {
        /// <summary>
        /// Oil pressure in bar. Normal range: 40-80 bar (varies by vehicle/engine).
        /// </summary>
        public decimal? OilPressureBar { get; set; }

        /// <summary>
        /// Oil level as percentage of full. Normal: 100%. Critical: &lt;50%.
        /// </summary>
        public decimal? OilLevelPercent { get; set; }

        /// <summary>
        /// Active Diagnostic Trouble Codes (DTCs) from the vehicle ECU.
        /// Empty list = no faults. Non-empty = maintenance or diagnostics required.
        /// </summary>
        public List<string> ActiveDTCs { get; set; } = new();

        /// <summary>
        /// The OBD protocol used to read this data (CAN, K-LINE, J1850).
        /// Informs which vehicle years and models this adapter supports.
        /// </summary>
        public string VehicleProtocol { get; set; } = string.Empty;

        /// <summary>
        /// UTC timestamp when this data was read from the vehicle.
        /// Critical for before/after comparison and audit trails.
        /// </summary>
        public DateTime ReadTime { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Summary of diagnostic health (for UI quick-check).
        /// </summary>
        public DiagnosticHealthStatus HealthStatus
        {
            get
            {
                if (ActiveDTCs.Count > 0) return DiagnosticHealthStatus.Fault;
                if (OilPressureBar.HasValue && (OilPressureBar < 40 || OilPressureBar > 200))
                    return DiagnosticHealthStatus.Warning;
                if (OilLevelPercent.HasValue && (OilLevelPercent < 50 || OilLevelPercent > 110))
                    return DiagnosticHealthStatus.Warning;
                return DiagnosticHealthStatus.Healthy;
            }
        }

        public override string ToString()
            => $"OBD [{VehicleProtocol}] Oil: {OilPressureBar}bar, {OilLevelPercent}% | DTCs: {ActiveDTCs.Count} | {HealthStatus}";
    }

    public enum DiagnosticHealthStatus
    {
        Healthy,
        Warning,
        Fault
    }
}
