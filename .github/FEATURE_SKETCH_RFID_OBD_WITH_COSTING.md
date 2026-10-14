# Feature: RFID + OBD-II Maintenance Workflow with Cost Transparency

## Overview

Empower DIY users to perform oil & filter maintenance safely, verify genuine parts via RFID, read vehicle diagnostics via OBD-II, and understand exactly what they're saving.

**Core Promise**: Affordability + Safety + Proof

---

## Hardware Architecture

### OBD-II D-Connector (DB9 Male)
Standard automotive diagnostic adapter. Supports:
- **Transports**: Serial (RS-232), USB, Bluetooth
- **Protocols**: CAN-BUS, K-LINE, J1850
- **Reads**: Oil pressure, oil level, fault codes
- **No writes** without explicit safety gates passing

### RFID/NFC Reader
USB or Bluetooth reader for scanning OEM part tags:
- **Verifies** oil filter authenticity and batch number
- **Checks** expiry dates
- **Flags** counterfeits
- **Confirms** genuine parts before use

---

## Enhanced Workflow (7 Screens)

### Screen 1: Hardware Initialization

```
┌─────────────────────────────────────────┐
│  Connect Your Tools                     │
├─────────────────────────────────────────┤
│                                         │
│  OBD-II D-Connector Adapter             │
│  Status: [Waiting for connection...]    │
│  Detected: ✗ None found                 │
│                                         │
│  Insert the OBD adapter into your       │
│  vehicle's OBD-II port (usually under   │
│  the steering wheel).                   │
│                                         │
│  RFID Reader                            │
│  Status: [Waiting for connection...]    │
│  Detected: ✗ None found                 │
│                                         │
│  Connect USB RFID reader to this device │
│  or enable Bluetooth and pair.          │
│                                         │
│                                         │
│  [RETRY]  [HELP]  [SKIP HARDWARE]      │
└─────────────────────────────────────────┘
```

**On Success:**
```
│  OBD-II D-Connector Adapter             │
│  Status: [Connected ✓]                  │
│  Vehicle: 2015 Land Rover Discovery     │
│  Protocol: K-LINE (legacy vehicle)      │
│                                         │
│  RFID Reader                            │
│  Status: [Connected ✓]                  │
│  Type: USB NFC Reader                   │
│                                         │
│  [CONTINUE]
```

---

### Screen 2: Pre-Service Vehicle Health (OBD Read)

```
┌─────────────────────────────────────────┐
│  Vehicle Health Check (BEFORE)          │
├─────────────────────────────────────────┤
│                                         │
│  Oil Pressure:      72 bar ⚠ LOW        │
│  Oil Level:         78% ✓ ACCEPTABLE    │
│  Active Fault Codes: 1 FOUND            │
│    - P0101 (MAF sensor circuit range)   │
│                                         │
│  Service Light:     ON (needs reset)    │
│                                         │
│  Baseline captured at:                  │
│  2026-01-15 14:30:00 UTC                │
│                                         │
│  This data will be compared after       │
│  maintenance to verify the service      │
│  improved your vehicle's health.        │
│                                         │
│  [NEXT: Verify Parts]  [BACK]           │
└─────────────────────────────────────────┘
```

---

### Screen 3: RFID Part Verification

```
┌─────────────────────────────────────────┐
│  Verify Your Parts (RFID Scan)          │
├─────────────────────────────────────────┤
│                                         │
│  Step 1: Oil Filter                     │
│  🔄 SCANNING... Hold filter near reader │
│                                         │
│  ✓ Part Found                           │
│    Mann Oil Filter HU718x               │
│    Manufacturer: Mann Filter            │
│    Batch #: 2025-Q4-89234               │
│    Manufacture: 2025-Q3                 │
│    Expiry: 2028-Q1 ✓ VALID              │
│                                         │
│  ✓ OEM Verified: YES (database match)   │
│  ✓ Not Counterfeit: No red flags        │
│  ✓ Price: GBP 24.99                     │
│                                         │
│  RFID Tag UID: A1B2C3D4E5F6 (tamper-   │
│  proof serial, prevents cloning)        │
│                                         │
│                                         │
│  Step 2: Sump Bolt/Washer (Optional)    │
│  [Scan or skip, part is not critical]   │
│                                         │
│  [CONTINUE]  [REJECT PART]  [RESCAN]   │
└─────────────────────────────────────────┘
```

---

### Screen 4: Step-by-Step Maintenance Guide

```
┌─────────────────────────────────────────┐
│  Oil & Filter Replacement (PERFORM)     │
├─────────────────────────────────────────┤
│                                         │
│  Safety Checklist:                      │
│  ☐ Engine OFF and cool (>40°C)         │
│  ☐ Park on level ground                 │
│  ☐ Drain pan ready for old oil          │
│  ☐ Wear safety glasses                  │
│  ☐ Have paper towels/rags ready         │
│                                         │
│  Step 1/5: Locate & Remove Old Filter   │
│  ────────────────────────────────────    │
│  Your filter is located:                │
│    • Top-right of engine bay            │
│    • Spin counter-clockwise to remove   │
│    • Drain old oil into pan (careful!)  │
│                                         │
│  ✓ You have 5 minutes to complete       │
│  [DONE] [SKIP] [NEED HELP]              │
│                                         │
│ Step 2/5: Clean Mounting Surface (...)  │
│ Step 3/5: Install New Filter (...)      │
│ Step 4/5: Add Oil (...)                 │
│ Step 5/5: Verify & Check (...)          │
│                                         │
│  [BACK]  [PAUSE]  [STOP MAINTENANCE]   │
└─────────────────────────────────────────┘
```

**As user completes each step:**
```
│ ✓ Step 1/5: Remove Old Filter [DONE]
│   Completed in 3 min 22 sec
│   OBD re-read: Oil pressure stable
│
│ ✓ Step 2/5: Clean Surface [DONE]
│
│ → Step 3/5: Install New Filter [IN PROGRESS]
│   [Optional: Scan the new filter to confirm]
│
│   Place new filter on mount, spin clockwise
│   until gasket touches, then ¾ turn more.
│
│   [RESCAN FILTER]  [DONE]
```

---

### Screen 5: Post-Service Vehicle Health (OBD Re-Read)

```
┌─────────────────────────────────────────┐
│  Vehicle Health Check (AFTER)           │
├─────────────────────────────────────────┤
│                                         │
│  Oil Pressure:      84 bar ✓ NORMAL     │
│  Oil Level:         92% ✓ FULL          │
│  Active Fault Codes: 0 (cleared!) ✓    │
│    Previous fault P0101 is RESOLVED     │
│                                         │
│  Service Light:     Still ON            │
│    (ready to reset now)                 │
│                                         │
│  Improvements Detected:                 │
│  ✓ Oil pressure +12 bar (good recovery) │
│  ✓ Oil level +14% (properly filled)     │
│  ✓ Fault codes cleared (service helped!)│
│  ✓ No new faults introduced             │
│                                         │
│  Safety Gate Verification:              │
│  ✓ Oil pressure normal? YES              │
│  ✓ Oil level normal? YES                 │
│  ✓ No active faults? YES                 │
│  ⚠ No leaks detected? (visual check)     │
│  ⚠ Waste oil handled safely? (confirm)  │
│                                         │
│  [NEXT: Final Checks]  [BACK]           │
└─────────────────────────────────────────┘
```

---

### Screen 6: Final Verification & Leak Check

```
┌─────────────────────────────────────────┐
│  Final Checks (BEFORE RESET)            │
├─────────────────────────────────────────┤
│                                         │
│  Visual Leak Inspection:                │
│  ☐ Check around new oil filter          │
│  ☐ Check sump bolt area for drips      │
│  ☐ Look under vehicle for pooling oil  │
│                                         │
│  Waste Oil Handling:                    │
│  Where did you dispose of the old oil?  │
│  ○ Recycling center (best ✓)            │
│  ○ Approved waste facility              │
│  ○ Drain at home (not recommended)      │
│  ☐ I managed waste oil responsibly      │
│                                         │
│  Maintenance Notes (Optional):          │
│  "Filter was dark brown, lots of metal  │
│   flakes. Good thing I replaced it."    │
│                                         │
│  [Continue when all checks are done]    │
│  [CONTINUE]  [BACK]                    │
└─────────────────────────────────────────┘
```

---

### Screen 7: Cost Breakdown & Savings

```
┌──────────────────────────────────────────┐
│  Maintenance Cost Summary & Your Savings │
├──────────────────────────────────────────┤
│                                          │
│  YOUR DIY COST:                          │
│  ────────────────────────────────────     │
│  Mann Oil Filter HU718x      GBP 24.99   │
│  5L Castrol 5W40 Synthetic   GBP 28.50   │
│  Sump Bolt & Washer Kit      GBP 3.20    │
│  Environmental Disposal Fee   GBP 2.00   │
│                                          │
│  Your Labor:                 GBP 0.00    │
│  ────────────────────────────────────     │
│  TOTAL DIY COST:             GBP 58.69   │
│                                          │
│                                          │
│  PROFESSIONAL DEALER QUOTE:              │
│  ────────────────────────────────────     │
│  Oil & Filter Service:       GBP 120.00  │
│  Labor (1 hour @ GBP 80/hr):  GBP 80.00  │
│  Fluids markup (parts cost × 1.5):       │
│                               GBP 45.00  │
│  ────────────────────────────────────     │
│  TOTAL DEALER COST:          GBP 245.00  │
│                                          │
│                                          │
│  💰 YOU SAVED:               GBP 186.31  │
│                                          │
│  Hardware Investment Analysis:           │
│  ────────────────────────────────────     │
│  OBD-II Adapter (one-time):  GBP 35.00   │
│  RFID Reader (one-time):     GBP 50.00   │
│  Total Hardware:             GBP 85.00   │
│                                          │
│  Savings per service:        GBP 186.31  │
│  Break-even point:           ~0.5 services│
│  (Hardware pays for itself on your      │
│   FIRST service! Use it again and you're│
│   in pure profit for years.)            │
│                                          │
│                                          │
│  Environmental Impact:                   │
│  ────────────────────────────────────     │
│  Waste oil disposed:         5.2 liters  │
│  Recycled responsibly        ✓ YES       │
│  Carbon offset value:        ~20 kg CO2  │
│  Your contribution to responsible       │
│  vehicle ownership: EXCELLENT            │
│                                          │
│                                          │
│  [GENERATE CERTIFICATE]  [RESET SERVICE LIGHT]  │
└──────────────────────────────────────────┘
```

---

### Screen 8: Maintenance Certificate (Final Record)

```
┌──────────────────────────────────────────┐
│  Maintenance Certificate                 │
├──────────────────────────────────────────┤
│                                          │
│  Certificate ID: MNT-2026-JLR-001834    │
│  Issue Date: 2026-01-15 15:47:33 UTC     │
│  Vehicle: 2015 Land Rover Discovery      │
│  VIN: SAJPM45HX9H225896 (last 8 digits)  │
│                                          │
│  ═══════════════════════════════════════  │
│  MAINTENANCE PERFORMED                   │
│  ═══════════════════════════════════════  │
│                                          │
│  ✓ Oil & Filter Service                  │
│  ✓ All Steps Completed                   │
│  ✓ Duration: 47 minutes                  │
│                                          │
│  Parts Verified (via RFID):              │
│  ✓ Mann Oil Filter HU718x (OEM genuine)  │
│    Batch: 2025-Q4-89234 | Tag: A1B2C3..  │
│  ✓ Castrol 5W40 (approved oil)           │
│  ✓ Sump Bolt Kit (OEM)                   │
│                                          │
│  ═══════════════════════════════════════  │
│  VEHICLE DIAGNOSTICS                     │
│  ═══════════════════════════════════════  │
│                                          │
│  Pre-Service:                 Post-Service:       │
│  • Oil Pressure: 72 bar       • Oil Pressure: 84 bar ↑ │
│  • Oil Level: 78%             • Oil Level: 92% ↑  │
│  • Faults: 1 (P0101)          • Faults: 0 ✓      │
│  • Service Light: ON          • Service Light: OFF ✓ │
│                                          │
│  ═══════════════════════════════════════  │
│  SAFETY GATES PASSED                     │
│  ═══════════════════════════════════════  │
│  ✓ Oil Level Normal         └─ 92%       │
│  ✓ Oil Pressure Normal      └─ 84 bar    │
│  ✓ No Active Fault Codes    └─ 0         │
│  ✓ No Leaks Detected        └─ confirmed │
│  ✓ Waste Oil Handled Safely └─ recycled  │
│                                          │
│  ═══════════════════════════════════════  │
│  FINANCIAL SUMMARY                       │
│  ═══════════════════════════════════════  │
│  DIY Cost:                   GBP 58.69   │
│  Dealer Equivalent:          GBP 245.00  │
│  Your Savings:               GBP 186.31  │
│  Hardware ROI:               100% ✓      │
│                                          │
│  ═══════════════════════════════════════  │
│  AUDIT & REFERENCE                       │
│  ═══════════════════════════════════════  │
│                                          │
│  QR Code:                                 │
│  ┌─────────────────────┐                 │
│  │ ████████████████    │                 │
│  │ ██ Certificate   ██  │                 │
│  │ ██ Details       ██  │ (Scannable)    │
│  │ ████████████████    │                 │
│  └─────────────────────┘                 │
│                                          │
│  This certificate proves you performed   │
│  this service with verified parts and    │
│  genuine diagnostics. Keep it for:       │
│    • Warranty documentation              │
│    • Service history resale value        │
│    • Insurance claims                    │
│                                          │
│                                          │
│ [SAVE PDF]  [EMAIL]  [SHARE QR]  [DONE] │
└──────────────────────────────────────────┘
```

---

## Cost Breakdown Data Model

### ServiceCostBreakdown
```
TotalCost:              GBP 58.69
DealerEstimatedCost:    GBP 245.00
SavingsVsDealer:        GBP 186.31
HardwareInvestment:     GBP 85.00 (one-time: OBD adapter + RFID reader)
ServicesUntilBreakEven: 0.5 (hardware pays for itself on first service!)
WasteOilLiters:         5.2
CurrencyCode:           GBP
```

### Line Items
```
1. Parts
   - Oil Filter (OEM via RFID scan)       GBP 24.99
   - Engine Oil 5L (user input or DB)     GBP 28.50
   - Sump Bolt Kit (RFID or estimate)     GBP 3.20
   Subtotal: GBP 56.69

2. Environmental
   - Waste Oil Disposal Fee               GBP 2.00

3. Tax (if applicable)
   - Local VAT/Sales Tax                  GBP 0.00 (already in prices)

4. Professional (for comparison only)
   - Dealer Labor (1 hr @ GBP 80/hr)      GBP 80.00
   - Fluids Markup (1.5×parts cost)       GBP 85.00
```

### ROI Analysis
```
Scenario: User owns this vehicle for 5 years (5 services)

Service 1:
  DIY Cost:        GBP 58.69
  Hardware Cost:   GBP 85.00 (one-time, amortized)
  Total (year 1):  GBP 143.69
  Dealer Cost:     GBP 245.00
  Savings (year 1): GBP 101.31

Service 2-5 (years 2-5):
  DIY Cost:        GBP 58.69 (hardware already paid)
  Dealer Cost:     GBP 245.00 (each time)
  Savings:         GBP 186.31 × 4 = GBP 745.24

Total 5-Year Savings: GBP 101.31 + GBP 745.24 = GBP 846.55
```

---

## Safety Gates (Unchanged, But Enhanced)

✅ **Workflow blocks reset until ALL checks pass:**

1. **Oil Level Normal** (80-110% post-service)
2. **Oil Pressure Normal** (40-80 bar post-service, varies by vehicle)
3. **No Active DTCs** (fault codes cleared or pre-existing confirmed safe)
4. **No Leaks Detected** (visual inspection confirmed by user)
5. **Waste Oil Handled Safely** (user chose approved disposal method)
6. **Parts Verified Genuine** (RFID-scanned, OEM database matched, not expired)

**Locked Until Manual Unlock**: Service light reset only fires if ALL gates show ✓

---

## Data Models Created

```
VehicleServiceTool.Core/Models/
├── OBDDiagnostics.cs              ✓ (vehicle health: pressure, level, DTCs)
├── RFIDPart.cs                    ✓ (scanned part: OEM, batch, expiry)
├── MaintenanceStepRecord.cs        ✓ (workflow step: before/after OBD, parts)
├── MaintenanceCertificate.cs       ✓ (final record: includes cost breakdown)
└── ServiceCostBreakdown.cs         ✓ NEW (line items, dealer comparison, ROI)

VehicleServiceTool.Core/Services/
├── IOBDAdapterService.cs           ✓ (hardware interface: connect, read, reset)
└── IRFIDScannerService.cs          ✓ (part scanning: verify, counterfeit check)
```

---

## Implementation Phases

### Phase 1: Foundation ✅
- [x] Data models (OBD, RFID, Steps, Certificate, Cost)
- [x] Service interfaces (hardware abstraction)
- [x] Safety gate logic

### Phase 2: Mock Services & Costing (Next)
- [ ] `DemoCostCalculator` — Static prices for parts + dealer estimates
- [ ] `DemoOBDAdapterService` — Simulated diagnostics
- [ ] `DemoRFIDScannerService` — Simulated part scans
- [ ] Integrate with existing `ServiceWorkflow`

### Phase 3: UI Integration
- [ ] Screens 1-8 in the Blazor web UI
- [ ] Real-time cost calculations
- [ ] Hardware status indicators

### Phase 4: Real Hardware
- [ ] OBD-II serial driver (DB9)
- [ ] USB/Bluetooth RFID driver
- [ ] Live OEM parts database

### Phase 5: Advanced Features
- [ ] Cloud storage for certificates
- [ ] QR code generation
- [ ] Counterfeit database integration
- [ ] Sustainability metrics (carbon offset)

---

## Key Consumer Benefits

✅ **Affordability**: See exactly what you're saving
✅ **Transparency**: Know where every penny goes (parts, waste disposal, etc.)
✅ **ROI**: Hardware investment breaks even on first service
✅ **Proof**: QR-code-backed certificate for warranty/resale
✅ **Safety**: OBD-II baseline confirms your work improved vehicle health
✅ **Genuine Parts**: RFID verification blocks counterfeits
✅ **Environmental**: Track waste oil disposal and carbon impact

---

## Questions for Implementation

1. **Pricing data source**: Use static lookup table, connect to real supplier APIs, or user-editable?
2. **Dealer estimate logic**: Use vehicle-make averages or let user input their local dealer quote?
3. **Tax handling**: Should app calculate VAT/sales tax based on location?
4. **Multi-currency**: Start with GBP or add EUR/USD/AUD?
5. **Hardware cost amortization**: Show one-time or spread across services?

Pick a phase and let's build! 🚀
