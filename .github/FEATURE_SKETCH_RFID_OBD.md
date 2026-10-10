# Feature Sketch: RFID + OBD-II Hardware Integration

## Overview
Enhance the maintenance workflow to:
1. **Identify genuine OEM parts via RFID** (oil filter, sump bolts, etc.)
2. **Read vehicle diagnostics via OBD-II D-connector adapter** (real vehicle state)
3. **Track each maintenance step with hardware verification**
4. **Generate tamper-evident maintenance records**

---

## Hardware Architecture

### OBD-II D-Connector Interface
```
Traditional OBD-II Serial Adapter (RS-232 DB9 male):
┌─────────────────────┐
│  1  2  3  4  5     │  ← DB9 male pins
│  6  7  8  9        │
└─────────────────────┘

Pin mapping (standard):
  Pin 4: GND (ground)
  Pin 5: Signal GND
  Pin 6: CAN High (or K-line on older vehicles)
  Pin 14: CAN Low (or L-line)
  Pin 16: +12V (some adapters)

Supported protocols:
  - OBD-II (CAN-BUS, K-LINE, J1850)
  - Read-only for diagnostics: oil pressure, oil level, DTC status
  - NO writes without explicit capability check + user confirmation
```

### RFID Reader Integration
```
NFC/RFID Reader (USB or Bluetooth):
  - Scans OEM part tags (13.56 MHz NFC Type 4)
  - Format: NDEF records with part number, batch, manufacturer, timestamp
  - Verify against authorized OEM database
  - Reject counterfeit or expired parts
```

---

## Workflow Integration

### Current Workflow (Read-Only):
```
[Connect] → [Inspect Vehicle] → [Confirm Oil Filter] → [Leak Check] → [Waste Handling] → [Reset Locked]
```

### Enhanced Workflow (with RFID + OBD):
```
[Connect Adapter]
	├─ OBD-II D-Connector: Detect vehicle + read current state
	├─ Query oil pressure, oil level, DTC status
	└─ Store baseline for comparison
		↓
[Scan Parts & Tools]
	├─ RFID scan: Oil filter (verify OEM, batch, expiry)
	├─ RFID scan: Sump bolt (if tagged)
	├─ Optional: Scan replacement washer, gasket tags
	└─ Reject if counterfeit or expired
		↓
[Perform Maintenance Steps]
	├─ Step 1: Remove old filter (visual confirmation)
	├─ Step 2: Install new filter (scan NFC tag on filter again to confirm installation)
	├─ Step 3: Replace sump bolt (scan if available)
	├─ Step 4: Use correct oil (user selects from approved list, scans if tagged)
	└─ Step 5: Refill oil
		↓
[Post-Maintenance Verification]
	├─ OBD-II re-read: Oil pressure, level, DTC cleared?
	├─ Leak inspection (visual)
	└─ Compare baseline vs. post-maintenance state
		↓
[Generate Maintenance Certificate]
	├─ Part scan records (genuine OEM verified ✓)
	├─ OBD-II diagnostics (before/after)
	├─ Timestamp, user confirmation
	└─ QR code for future audits
```

---

## Data Model

### New Models

#### `HardwareAdapter.cs` (Hardware Detection)
```csharp
public interface IHardwareAdapter : IDiagnosticAdapter
{
	// OBD-II connection status
	bool IsOBDConnected { get; }
	string OBDAdapterType { get; } // "DB9 Serial", "USB", "Bluetooth"

	// OBD-II diagnostics (read-only)
	Task<OBDDiagnostics> ReadOBDStateAsync();
}

public class OBDDiagnostics
{
	public decimal? OilPressureBar { get; set; }
	public decimal? OilLevelPercent { get; set; }
	public List<string> ActiveDTCs { get; set; } = new();
	public DateTime ReadTime { get; set; }
	public string VehicleProtocol { get; set; } // "CAN", "K-LINE", "J1850"
}
```

#### `RFIDPart.cs` (Part Identification)
```csharp
public class RFIDPart
{
	public string PartNumber { get; set; }
	public string PartName { get; set; } // "Oil Filter OEM XYZ123"
	public string Manufacturer { get; set; }
	public string BatchNumber { get; set; }
	public DateTime ManufactureDate { get; set; }
	public DateTime ExpiryDate { get; set; }
	public bool IsCounterfeit { get; set; } // Check against OEM database
	public string TagUID { get; set; } // NFC tag unique ID (tamper-proof)
	public DateTime ScannedTime { get; set; }
}
```

#### `MaintenanceStepRecord.cs` (Step Verification)
```csharp
public class MaintenanceStepRecord
{
	public int StepNumber { get; set; }
	public string StepName { get; set; } // "Remove old filter"
	public string StepDescription { get; set; }
	public MaintenanceStepStatus Status { get; set; }

	// RFID verification (if applicable)
	public List<RFIDPart> ScannedParts { get; set; } = new();

	// OBD verification (if applicable)
	public OBDDiagnostics? OBDStateBeforeStep { get; set; }
	public OBDDiagnostics? OBDStateAfterStep { get; set; }

	public DateTime StartTime { get; set; }
	public DateTime? CompletedTime { get; set; }
	public string? UserNotes { get; set; }
}

public enum MaintenanceStepStatus { Pending, InProgress, Verified, Skipped, Failed }
```

#### `MaintenanceCertificate.cs` (Final Record)
```csharp
public class MaintenanceCertificate
{
	public string CertificateId { get; set; } // GUID for audits
	public DateTime IssuedDate { get; set; }
	public VehicleIdentity Vehicle { get; set; }
	public string MaintenanceType { get; set; } // "Oil & Filter Service"

	// Hardware verification
	public OBDDiagnostics PreServiceDiagnostics { get; set; }
	public OBDDiagnostics PostServiceDiagnostics { get; set; }

	// Parts verification
	public List<RFIDPart> VerifiedParts { get; set; } = new();

	// Step records
	public List<MaintenanceStepRecord> CompletedSteps { get; set; } = new();

	// Safety & compliance
	public bool OilLevelNormal { get; set; }
	public bool OilPressureNormal { get; set; }
	public bool NoActiveDTCs { get; set; }
	public bool NoLeaksDetected { get; set; }
	public bool WasteOilHandledSafely { get; set; }

	// Audit trail
	public string QRCodeData { get; set; } // Encode certificate ID + vehicle VIN
	public string UserSignature { get; set; } // Digital confirmation
}
```

---

## Service Layer

### `IOBDAdapterService.cs` (Hardware Interface)
```csharp
public interface IOBDAdapterService
{
	// Detect and connect to OBD-II adapter
	Task<bool> DetectAdapterAsync();
	Task ConnectAsync(string portName = "AUTO"); // COM3, /dev/ttyUSB0, etc.
	Task DisconnectAsync();

	// Read vehicle state
	Task<OBDDiagnostics> ReadStateAsync();
	Task<VehicleIdentity> IdentifyVehicleAsync(); // VIN, year, make, model

	// Verify reset is safe
	Task<bool> CanResetServiceLightAsync();
	Task<bool> ResetServiceLightAsync(); // Only if all checks pass
}
```

### `IRFIDScannerService.cs` (Part Identification)
```csharp
public interface IRFIDScannerService
{
	// Detect and connect to RFID reader
	Task<bool> DetectReaderAsync();
	Task ConnectAsync(); // USB or Bluetooth

	// Scan and verify parts
	Task<RFIDPart> ScanPartAsync(TimeSpan timeout = default);
	Task<bool> VerifyPartIsOEMAsync(RFIDPart part); // Query OEM database
	Task<bool> CheckPartExpiryAsync(RFIDPart part);

	// Detect counterfeits
	Task<CounterfeitCheckResult> AnalyzePartAsync(RFIDPart part);
}

public class CounterfeitCheckResult
{
	public bool IsLikely Counterfeit { get; set; }
	public List<string> FlaggedIndicators { get; set; }
	public string Recommendation { get; set; } // "REJECT", "VERIFY_FURTHER", "ACCEPT"
}
```

### `IMaintenanceWorkflowWithHardware.cs` (Enhanced Workflow)
```csharp
public interface IMaintenanceWorkflowWithHardware : IServiceWorkflow
{
	// Hardware setup
	Task InitializeHardwareAsync(OBDPort obd, RFIDPort rfid);
	Task<HardwareReadiness> CheckHardwareReadinessAsync();

	// Pre-maintenance
	Task<OBDDiagnostics> CapturePreServiceStateAsync();
	Task<List<RFIDPart>> ScanAllRequiredPartsAsync();

	// Step-by-step execution with verification
	Task<MaintenanceStepRecord> ExecuteStepAsync(int stepNumber, string description);
	Task VerifyStepWithOBDAsync(MaintenanceStepRecord step);
	Task VerifyStepWithRFIDAsync(MaintenanceStepRecord step, string expectedPartNumber);

	// Post-maintenance
	Task<OBDDiagnostics> CapturePostServiceStateAsync();
	Task<MaintenanceCertificate> GenerateCertificateAsync();

	// Safety gates (still enforced!)
	Task<ServiceResetPermission> CanResetAsync();
}
```

---

## UI Workflow Flow

### Screen 1: Hardware Initialization
```
┌─────────────────────────────────────────┐
│  Connect Your Tools                     │
├─────────────────────────────────────────┤
│                                         │
│  🔌 OBD-II D-Connector Adapter         │
│     Status: [Connected ✓]              │
│     Detected: DB9 Serial on COM3       │
│     Vehicle: 2015 LandRover Discovery  │
│                                         │
│  📡 RFID Reader                        │
│     Status: [Waiting for device...]    │
│     ⚠️  Connect USB RFID reader        │
│                                         │
│  [CONTINUE]  [HELP]                    │
└─────────────────────────────────────────┘
```

### Screen 2: Pre-Service Diagnostics
```
┌─────────────────────────────────────────┐
│  Vehicle Health Check (Pre-Service)    │
├─────────────────────────────────────────┤
│                                         │
│  Oil Pressure:      78 bar ✓ NORMAL     │
│  Oil Level:         85% ✓ GOOD          │
│  Active Fault Codes: NONE ✓ CLEAR      │
│  Service Light:     ON (awaiting reset) │
│                                         │
│  ⚠️ Baseline captured at:               │
│     2026-01-15 14:30:00 UTC             │
│                                         │
│  [NEXT: Scan Parts]  [BACK]             │
└─────────────────────────────────────────┘
```

### Screen 3: RFID Part Scanning
```
┌─────────────────────────────────────────┐
│  Verify Your Parts                      │
├─────────────────────────────────────────┤
│                                         │
│  Step 1: Scan Oil Filter                │
│  🔄 SCANNING...                         │
│  [Hold filter NFC tag near reader]      │
│                                         │
│  Part Found: Mann Oil Filter HU718x     │
│  OEM Verified: ✓ AUTHENTIC              │
│  Batch #: 2025-Q4-89234                 │
│  Expiry: 2028-Q1 ✓ VALID                │
│                                         │
│  Step 2: Scan Sump Bolt (Optional)      │
│  [Place tag near reader]                │
│                                         │
│  [CONTINUE] [REJECT PART]               │
└─────────────────────────────────────────┘
```

### Screen 4: Step-by-Step Maintenance
```
┌─────────────────────────────────────────┐
│  Oil & Filter Replacement Guide         │
├─────────────────────────────────────────┤
│                                         │
│ Step 1/5: Remove Old Filter             │
│ ✓ [Safety glasses on?]                  │
│ ✓ [Engine cool (>40°C warning)]         │
│ ⚠ [Drain pan ready]                     │
│                                         │
│  Physical verification:                 │
│  You'll remove the old filter and       │
│  dispose of oil safely (see guide).     │
│                                         │
│  [NEXT]  [Show me how]  [CALL SUPPORT] │
│                                         │
│ ─────────────────────────────────────   │
│ Step 2/5: Install New Filter (Pending)  │
│ Step 3/5: Add Oil (Pending)             │
│ Step 4/5: Check Level & Pressure (...)  │
│ Step 5/5: Review & Certificate (...)    │
└─────────────────────────────────────────┘
```

### Screen 5: Post-Service Verification
```
┌─────────────────────────────────────────┐
│  Vehicle Health Check (Post-Service)   │
├─────────────────────────────────────────┤
│                                         │
│  Oil Pressure:      82 bar ✓ IMPROVED   │
│  Oil Level:         92% ✓ FULL          │
│  Active Fault Codes: NONE ✓ CLEAR      │
│  Service Light:     [Attempting reset...]│
│                                         │
│  Changes detected:                      │
│  • Oil pressure +4 bar (healthy)        │
│  • Oil level +7% (correctly filled)     │
│  ✓ Service reset READY                  │
│                                         │
│  [RESET SERVICE LIGHT]  [BACK]          │
└─────────────────────────────────────────┘
```

### Screen 6: Maintenance Certificate
```
┌─────────────────────────────────────────┐
│  Maintenance Certificate                │
├─────────────────────────────────────────┤
│                                         │
│  Certificate ID: MNT-2026-001834        │
│  Date: 2026-01-15 15:47:33 UTC          │
│                                         │
│  ✓ Vehicle: 2015 LandRover Discovery   │
│  ✓ Parts Verified: Mann HU718x (OEM)    │
│  ✓ Pre-Service: 78 bar, 85% oil         │
│  ✓ Post-Service: 82 bar, 92% oil        │
│  ✓ Fault Codes: Cleared                 │
│  ✓ No Leaks Detected                    │
│  ✓ Waste Oil Handled Safely             │
│                                         │
│        ┌──────────────────┐             │
│        │  █████████████   │             │
│        │  █████████████   │ QR Code     │
│        │  █████████████   │ (Audit)     │
│        │  █████████████   │             │
│        └──────────────────┘             │
│                                         │
│  [SAVE PDF] [EMAIL] [SHARE QR] [DONE]  │
└─────────────────────────────────────────┘
```

---

## Safety Gates (Unchanged)

✅ **These remain locked until ALL checks pass:**
1. OBD-II detects healthy oil pressure
2. Oil level within normal range
3. All RFID parts verified as OEM & non-expired
4. User confirms leak inspection
5. User confirms waste oil disposal
6. Service light reset succeeds

---

## Implementation Roadmap

### Phase 1 (Foundation)
- [ ] Add `RFIDPart`, `OBDDiagnostics`, `MaintenanceStepRecord` models
- [ ] Implement `IOBDAdapterService` (serial mock first, real DB9 later)
- [ ] Implement `IRFIDScannerService` (mock RFID reader)
- [ ] Extend existing `ServiceWorkflow` with hardware methods

### Phase 2 (UI Integration)
- [ ] Add hardware detection screens
- [ ] Add RFID scanning UI with NFC tag reader
- [ ] Display pre/post OBD diagnostics
- [ ] Step-by-step verification screens

### Phase 3 (Hardware)
- [ ] Real OBD-II serial driver (DB9 RS-232 adapter)
- [ ] Real RFID/NFC reader integration (USB or Bluetooth)
- [ ] OEM parts database lookup

### Phase 4 (Audit & Compliance)
- [ ] QR code generation for certificates
- [ ] Tamper-evident sealing
- [ ] Cloud storage option for service records
- [ ] Counterfeit detection database

---

## Questions to Clarify Next

1. **OBD Protocol**: Start with serial K-LINE (older cars) or go straight to CAN-BUS (newer)?
2. **RFID Hardware**: USB NFC reader (simpler) or embed Bluetooth BLE reader?
3. **OEM Database**: Start with test data or integrate a real OEM API?
4. **Storage**: Keep records locally or prepare for cloud backup?

This sketch maps the full feature. Where should we start building?
