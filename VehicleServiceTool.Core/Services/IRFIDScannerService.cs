using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VehicleServiceTool.Core.Models;
using VehicleServiceTool.Models;

namespace VehicleServiceTool.Core.Services
{
    /// <summary>
    /// Interface for interacting with RFID/NFC readers.
    /// Scans OEM part tags, verifies authenticity, and flags counterfeits.
    /// Supports USB and Bluetooth readers.
    /// </summary>
    public interface IRFIDScannerService
    {
        /// <summary>
        /// True if an RFID reader is detected and ready.
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// Human-readable reader type (e.g., "USB NFC Reader", "Bluetooth RFID").
        /// </summary>
        string ReaderType { get; }

        // ========== Connection Management ==========

        /// <summary>
        /// Scan system for available RFID readers.
        /// Attempts auto-connect if exactly one reader is found.
        /// </summary>
        /// <returns>True if a reader was detected and connected automatically.</returns>
        Task<bool> DetectReaderAsync();

        /// <summary>
        /// Connect to a specific RFID reader.
        /// Portname examples: "COM4" (USB serial), "/dev/ttyUSB1", "BT_ADDRESS".
        /// </summary>
        /// <param name="portName">Serial port or Bluetooth address. Null = auto-detect.</param>
        Task ConnectAsync(string? portName = null);

        /// <summary>
        /// Disconnect from the reader.
        /// </summary>
        Task DisconnectAsync();

        // ========== Part Scanning & Verification ==========

        /// <summary>
        /// Wait for an RFID/NFC tag to be scanned.
        /// UI should display "Tap tag near reader" message.
        /// Blocks until a tag is detected or timeout expires.
        /// </summary>
        /// <param name="timeout">How long to wait for a tag. Default: 10 seconds.</param>
        /// <returns>Parsed RFIDPart if tag was read successfully, null if timeout.</returns>
        Task<RFIDPart?> ScanPartAsync(TimeSpan? timeout = null);

        /// <summary>
        /// Verify that a scanned part is genuine OEM.
        /// Queries an OEM database via batch number and part number.
        /// Marks it as counterfeit if not found or if batch is recalled.
        /// </summary>
        /// <param name="part">The RFID part that was scanned.</param>
        /// <returns>True if part is verified as OEM; false if counterfeit or not found.</returns>
        Task<bool> VerifyPartIsOEMAsync(RFIDPart part);

        /// <summary>
        /// Check if a part is expired (ScannedTime &gt; ExpiryDate).
        /// </summary>
        /// <returns>True if part is still valid; false if expired.</returns>
        Task<bool> CheckPartExpiryAsync(RFIDPart part);

        /// <summary>
        /// Deep analysis of a part for counterfeiting indicators.
        /// Checks tag UID cloning, batch number validity, manufacturer records, etc.
        /// </summary>
        /// <param name="part">The RFID part to analyze.</param>
        /// <returns>Result with risk assessment and recommendation.</returns>
        Task<CounterfeitCheckResult> AnalyzePartAsync(RFIDPart part);

        // ========== Database Queries ==========

        /// <summary>
        /// Look up part details (manufacturer, expiry, approved status) from OEM database.
        /// </summary>
        /// <param name="partNumber">The OEM part number.</param>
        /// <returns>Part metadata if found, null if unknown.</returns>
        Task<RFIDPart?> LookupPartAsync(string partNumber);

        /// <summary>
        /// Get list of approved oil filter part numbers for a specific vehicle.
        /// Used to validate compatibility during scan.
        /// </summary>
        /// <param name="vehicleIdentity">The vehicle to get part compatibility for.</param>
        /// <returns>List of approved part numbers.</returns>
        Task<List<string>> GetApprovedPartsAsync(VehicleIdentity vehicleIdentity);
    }

    /// <summary>
    /// Result of counterfeit analysis.
    /// </summary>
    public class CounterfeitCheckResult
    {
        /// <summary>
        /// True if the part is likely counterfeit or suspicious.
        /// </summary>
        public bool IsLikelyCounterfeit { get; set; }

        /// <summary>
        /// Specific indicators that triggered a counterfeit flag.
        /// Examples: "Tag UID matches 3 other scans", "Batch number not in database", etc.
        /// </summary>
        public List<string> FlaggedIndicators { get; set; } = new();

        /// <summary>
        /// Recommendation for the maintenance workflow.
        /// "ACCEPT": Part is verified genuine.
        /// "VERIFY_FURTHER": Part is suspicious; operator should contact OEM or skip.
        /// "REJECT": Part is definitely counterfeit; workflow blocks its use.
        /// </summary>
        public string Recommendation { get; set; } = "VERIFY_FURTHER";

        /// <summary>
        /// Confidence score (0.0 = unknown, 1.0 = definitely counterfeit/genuine).
        /// </summary>
        public decimal ConfidenceScore { get; set; }

        public override string ToString()
            => $"{Recommendation} | Confidence: {ConfidenceScore:P} | Flags: {FlaggedIndicators.Count}";
    }
}
