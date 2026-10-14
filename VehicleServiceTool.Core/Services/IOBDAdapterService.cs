using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VehicleServiceTool.Core.Models;
using VehicleServiceTool.Models;

namespace VehicleServiceTool.Core.Services
{
    /// <summary>
    /// Interface for communicating with OBD-II adapters (D-shaped DB9 connectors).
    /// Supports serial (RS-232), USB, and Bluetooth transports.
    /// Handles vehicle identification and diagnostic reads (no writes without explicit gates).
    /// </summary>
    public interface IOBDAdapterService
    {
        /// <summary>
        /// True if an OBD-II adapter is detected and connected.
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// Human-readable adapter type (e.g., "DB9 Serial on COM3", "USB ELM327", "Bluetooth").
        /// </summary>
        string AdapterType { get; }

        // ========== Connection Management ==========

        /// <summary>
        /// Scan system for available OBD adapters.
        /// Returns list of ports (COM3, /dev/ttyUSB0, Bluetooth addresses, etc.).
        /// Attempts auto-connect if exactly one adapter is found.
        /// </summary>
        /// <returns>True if an adapter was detected and connected automatically.</returns>
        Task<bool> DetectAdapterAsync();

        /// <summary>
        /// Explicitly connect to an OBD adapter.
        /// Port examples: "COM3" (Windows serial), "/dev/ttyUSB0" (Linux), "BT_ADDRESS" (Bluetooth).
        /// If portName is empty/null, attempts auto-detection.
        /// </summary>
        /// <param name="portName">Serial port, device path, or Bluetooth address. Null = auto-detect.</param>
        /// <exception cref="InvalidOperationException">If adapter is not found or connection fails.</exception>
        Task ConnectAsync(string? portName = null);

        /// <summary>
        /// Disconnect from the OBD adapter.
        /// </summary>
        Task DisconnectAsync();

        // ========== Vehicle Identification ==========

        /// <summary>
        /// Read vehicle VIN and identify year, make, model.
        /// Queries the vehicle's ECU (usually available via OBD-II PID).
        /// May also query the manufacturer catalog for match.
        /// </summary>
        /// <returns>VehicleIdentity if successful, null if ECU doesn't support reads.</returns>
        Task<VehicleIdentity?> IdentifyVehicleAsync();

        // ========== Diagnostic Reads ==========

        /// <summary>
        /// Read current vehicle health state (oil pressure, level, DTCs, protocol used).
        /// This is the primary diagnostic snapshot for before/after comparison.
        /// Non-blocking read; should complete in &lt; 2 seconds.
        /// </summary>
        /// <exception cref="InvalidOperationException">If adapter is not connected.</exception>
        Task<OBDDiagnostics> ReadDiagnosticsAsync();

        /// <summary>
        /// Ask the adapter which OBD protocol(s) it supports.
        /// Example: "CAN-BUS (11-bit)", "K-LINE", "J1850 VPW", etc.
        /// Helps determine which vehicle years/models this adapter can support.
        /// </summary>
        Task<List<string>> GetSupportedProtocolsAsync();

        // ========== Service Light Reset (Gated) ==========

        /// <summary>
        /// Check if service reset is permitted.
        /// Gated by consumer workflow: all safety checks must pass first.
        /// </summary>
        /// <param name="maintenanceCertificate">The completed service record with all gate checks.</param>
        /// <returns>True if all gates pass and reset is safe.</returns>
        Task<bool> CanResetServiceLightAsync(MaintenanceCertificate maintenanceCertificate);

        /// <summary>
        /// Reset the service light / maintenance reminder.
        /// ONLY callable if CanResetServiceLightAsync returned true.
        /// This is a write operation; the adapter blocks it unless explicitly permitted.
        /// </summary>
        /// <exception cref="InvalidOperationException">If safety gates did not pass.</exception>
        Task ResetServiceLightAsync();

        /// <summary>
        /// Indicate that the write permission should be used.
        /// (Optional: some adapters use a physical switch; this is for software gating.)
        /// </summary>
        Task UnlockWritePermissionAsync();
    }

    /// <summary>
    /// Hardcoded port names for testing / demo purposes.
    /// </summary>
    public static class OBDPortDefaults
    {
        public const string AutoDetect = "AUTO";
        public const string WindowsComPort = "COM3";
        public const string LinuxSerialPort = "/dev/ttyUSB0";
        public const string BluetoothFormat = "BT_ADDRESS";
    }
}
