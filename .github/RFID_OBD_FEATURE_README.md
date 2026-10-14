# RFID + OBD-II Hardware Integration Feature

## Overview

This feature enables the JLR Service Help Tool to:

1. **Verify Genuine Parts via RFID/NFC** — Scan OEM oil filters, bolts, and service parts to confirm authenticity and check expiry
2. **Read Vehicle Diagnostics via OBD-II** — Connect standard DB9 D-connector adapters to read oil pressure, oil level, and fault codes
3. **Track Maintenance Steps with Hardware Verification** — Each step is timestamped and can be tied to RFID scans and OBD readings
4. **Generate Tamper-Proof Maintenance Certificates** — Complete audit trail with before/after diagnostics and verified parts

## Architecture

### Hardware Interfaces

#### OBD-II Adapter (D-Connector/DB9)
- Standard automotive diagnostic protocol
- Supported transports: Serial (RS-232), USB, Bluetooth
- Read-only for customer use; service reset gated by safety checks
- Protocol support: CAN-BUS, K-LINE, J1850
- Typical pins:
  - Pin 4: Ground
  - Pin 5: Signal Ground
  - Pin 6: CAN High / K-Line
  - Pin 14: CAN Low
  - Pin 16: +12V (some adapters)

#### RFID/NFC Reader
- USB or Bluetooth connection
- 13.56 MHz NFC Type 4 tags (industry standard)
- Reads NDEF records embedded in OEM parts
- Verifies against OEM database (batch number, expiry, authenticity)

### Data Model

**`OBDDiagnostics`** — Vehicle health snapshot
- Oil pressure (bar)
- Oil level (%)
- Active fault codes (DTCs)
- Protocol type and read timestamp

**`RFIDPart`** — Scanned part record
- Part number, manufacturer, batch number
- Manufacture/expiry dates
- NFC tag UID (tamper-proof identifier)
- Counterfeit flag and scanning timestamp

**`MaintenanceStepRecord`** — Single workflow step
- Step name, description, status
- Scanned parts used in this step
- OBD diagnostics before/after the step
- User notes and duration

**`MaintenanceCertificate`** — Final service record
- Vehicle identity and service type
- Pre/post OBD diagnostics
- All verified parts (with RFID scans)
- All workflow steps completed
- Safety gate verification (oil level, pressure, leaks, waste handling)
- QR code for audit/warranty reference

### Service Interfaces

#### `IOBDAdapterService`
```csharp
Task<bool> DetectAdapterAsync()              // Auto-detect and connect
Task ConnectAsync(string? portName)          // Explicit connection
Task<VehicleIdentity?> IdentifyVehicleAsync() // Read VIN/year/model
Task<OBDDiagnostics> ReadDiagnosticsAsync()  // Get current vehicle state
Task<bool> CanResetServiceLightAsync(...)    // Check if reset is safe
Task ResetServiceLightAsync()                // Perform reset (gated)
```

#### `IRFIDScannerService`
```csharp
Task<bool> DetectReaderAsync()                         // Auto-detect
Task<RFIDPart?> ScanPartAsync(TimeSpan? timeout)       // Wait for tag
Task<bool> VerifyPartIsOEMAsync(RFIDPart part)         // Check authenticity
Task<CounterfeitCheckResult> AnalyzePartAsync(part)    // Deep counterfeit analysis
Task<List<string>> GetApprovedPartsAsync(vehicle)      // Compatibility list
```

## Consumer Workflow

### Current Workflow (Read-Only Demo)
```
[Connect] → [Inspect Visually] → [Confirm by Checklist] → [Verify Reset OK] → [Lock Reset]
```

### Enhanced Workflow (with RFID + OBD)
```
┌─ [Connect OBD-II D-Connector]
│  └─ Read baseline: oil pressure, oil level, fault codes
│
├─ [Scan Parts with RFID Reader]
│  ├─ Scan oil filter → Verify OEM, checks expiry, flags counterfeits
│  ├─ Scan sump bolt → Confirm genuine (if tagged)
│  └─ Reject if counterfeit or expired
│
├─ [Perform Maintenance Steps]
│  ├─ Step 1: Remove old filter (visual confirmation)
│  ├─ Step 2: Install new filter (optional: re-scan to confirm placement)
│  ├─ Step 3: Add approved oil (scan oil canister if available)
│  └─ Repeat OBD checks after each critical step
│
├─ [Post-Maintenance Verification]
│  ├─ Re-read OBD: oil pressure, oil level (should improve/normalize)
│  ├─ Re-read DTCs (old codes cleared, no new codes)
│  └─ Visual leak inspection
│
└─ [Issue Certificate]
   ├─ QR code: Certificate ID + VIN + service date
   ├─ Maintenance history: all steps, parts, and diagnostics
   └─ Permission: Reset service light ONLY if all gates pass
```

## Safety Gates (Unchanged)

✅ **Workflow blocks reset until ALL gates pass:**

1. **Oil Level Normal** — Post-service oil level 80-110% (vehicle-dependent)
2. **Oil Pressure Normal** — Post-service oil pressure in healthy range (typically 40-80 bar)
3. **No Active DTCs** — All fault codes cleared or confirmed safe
4. **No Leaks Detected** — User confirms visual leak inspection
5. **Waste Oil Handled Safely** — User confirms oil disposal method (recycling center, etc.)
6. **Parts Verified Genuine** — All RFID-scanned parts passed OEM verification

## Files Created

```
VehicleServiceTool.Core/
├── Models/
│   ├── OBDDiagnostics.cs              (vehicle health snapshot)
│   ├── RFIDPart.cs                    (scanned part record)
│   ├── MaintenanceStepRecord.cs        (workflow step detail)
│   └── MaintenanceCertificate.cs       (final service record)
│
└── Services/
	├── IOBDAdapterService.cs           (OBD-II interface contract)
	└── IRFIDScannerService.cs          (RFID reader interface contract)

.github/
└── FEATURE_SKETCH_RFID_OBD.md         (full feature design with UI flow)
```

## Implementation Roadmap

### Phase 1: Foundation (Models + Interfaces) ✅
- [x] Create OBD and RFID data models
- [x] Define service interfaces
- [x] Document safety gates and workflow

### Phase 2: Mock Implementations (Ready for UI)
- [ ] `DemoOBDAdapterService` — Simulated vehicle diagnostics
- [ ] `DemoRFIDScannerService` — Simulated part scanning
- [ ] Integrate with `ServiceWorkflow` for step tracking

### Phase 3: UI Integration
- [ ] Screens 1-6 (Hardware setup → Certificate)
- [ ] Real-time OBD/RFID feedback
- [ ] Step verification UI

### Phase 4: Real Hardware Drivers
- [ ] Serial OBD driver (RS-232 DB9)
- [ ] USB/Bluetooth RFID driver
- [ ] OEM parts database connector

### Phase 5: Audit & Deployment
- [ ] QR code generation
- [ ] Cloud storage for records (optional)
- [ ] Counterfeit database integration

## How to Use (Next Steps)

1. **Review the Feature Sketch**: Open `.github/FEATURE_SKETCH_RFID_OBD.md` for full UI/workflow design
2. **Examine the Models**: Review the data classes in `VehicleServiceTool.Core/Models/`
3. **Implement Mock Services**: Create `DemoOBDAdapterService` and `DemoRFIDScannerService` for testing
4. **Build UI**: Update the Blazor web UI for supported, safe service guidance and step-by-step verification
5. **Integrate with Workflow**: Extend `ServiceWorkflow` to call OBD/RFID services at the right points

## Questions?

- **OBD Protocol**: Want to start with K-LINE (older vehicles) or CAN-BUS (newer)?
- **RFID Hardware**: Prefer USB reader (simple) or Bluetooth (wireless)?
- **OEM Database**: Should we start with mock data or integrate a real OEM API?
- **Storage**: Local-only or prepare for cloud backup?

Let me know, and I can start Phase 2 (mock implementations) right away!
