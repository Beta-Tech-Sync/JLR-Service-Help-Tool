using System;

namespace VehicleServiceTool.Core.Models
{
    /// <summary>
    /// Represents an RFID-scanned part (oil filter, bolt, washer, etc.).
    /// Each scan is timestamp + UID for tamper-proof audit trail.
    /// </summary>
    public class RFIDPart
    {
        /// <summary>
        /// OEM part number (e.g., "HU718x" for Mann filters).
        /// Used to verify against authorized OEM database.
        /// </summary>
        public string PartNumber { get; set; } = string.Empty;

        /// <summary>
        /// Human-readable part name (e.g., "Oil Filter HU718x").
        /// Displayed to consumer for easy identification.
        /// </summary>
        public string PartName { get; set; } = string.Empty;

        /// <summary>
        /// Manufacturer name from the NFC tag.
        /// </summary>
        public string Manufacturer { get; set; } = string.Empty;

        /// <summary>
        /// Manufacturing batch or lot number from the tag.
        /// Cross-reference against recall/counterfeit databases.
        /// </summary>
        public string BatchNumber { get; set; } = string.Empty;

        /// <summary>
        /// Date part was manufactured (from tag or database).
        /// Used to validate part freshness.
        /// </summary>
        public DateTime ManufactureDate { get; set; }

        /// <summary>
        /// Expiry/best-by date for this part (from tag or database).
        /// Older parts may have degraded performance or elastomers.
        /// </summary>
        public DateTime ExpiryDate { get; set; }

        /// <summary>
        /// Unique identifier of the NFC/RFID tag itself.
        /// Cannot be changed; used to detect tag cloning.
        /// </summary>
        public string TagUID { get; set; } = string.Empty;

        /// <summary>
        /// UTC timestamp when this tag was scanned.
        /// Audit trail: proves the scan happened and when.
        /// </summary>
        public DateTime ScannedTime { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Whether this part has been flagged as likely counterfeit.
        /// Set by <see cref="IRFIDScannerService.AnalyzePartAsync"/>.
        /// </summary>
        public bool IsCounterfeit { get; set; }

        /// <summary>
        /// True if part has expired (ScannedTime &gt; ExpiryDate).
        /// Maintenance workflow blocks use of expired parts.
        /// </summary>
        public bool IsExpired => DateTime.UtcNow > ExpiryDate;

        /// <summary>
        /// Free-text notes from the RFID tag (e.g., "Original packaging").
        /// </summary>
        public string Notes { get; set; } = string.Empty;

        public override string ToString()
            => $"{PartName} ({PartNumber}) | Batch: {BatchNumber} | Scanned: {ScannedTime:G}";
    }
}
