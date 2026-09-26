# BETA Service Vehicle Tool v0.25

A consumer-focused Android and Windows starter for general vehicle service guidance.

## Current status

This first slice includes the MAUI UI, a layered diagnostic adapter contract, generic vehicle identity, a safe demo adapter, vehicle/fault read workflow, and a guarded service-reset workflow. The reset gate now follows a consumer-first checklist: inspect the vehicle, confirm oil-filter replacement, pass a leak inspection, record safe waste-oil handling, and only then unlock the reset. The app also adds guidance for safety, budget protection, and greenhouse-gas reduction so the operator can see why the reset is still locked and how disciplined maintenance can keep a current vehicle reliable long enough to save for a future upgrade. The demo adapter remains read-only and never sends an ECU write.

The app includes selected 2010-2016 V6/V8 lookup profiles across SUV and sedan vehicle types. A profile match is only a lookup aid, not proof of diagnostic support: any service operation requires verified protocol coverage for the model year, engine, market, control module, and adapter. Manufacturer names are omitted from consumer-facing vehicle records. Vehicle details are currently shown during the session only; persistent history storage is not implemented.

Oil-level data may be read from a vehicle once a compatible adapter is implemented. An oil filter is generally not an electronically sensed component, so the app treats filter replacement as a deliberate maintenance confirmation rather than inventing a sensor reading. Unknown or contradictory readings must block reset. The audit-ready summary in the UI is meant to support maintenance checklist evidence without enabling unrelated or unsafe write operations.

## Prerequisites

- Windows 10/11
- Visual Studio 2022 with the .NET MAUI workload, or the matching .NET SDK and MAUI workloads
- Android SDK/emulator for Android builds
- A tested, vehicle-compatible BLE or USB adapter; this starter currently uses a read-only demo adapter

## Run

Open `VehicleServiceTool.csproj` in Visual Studio and choose either an Android emulator/device or a Windows target. The current app uses a non-writing demo adapter and is not ready for live vehicle operation.

## Architecture

- `Views/`: simple consumer workflow
- `Models/`: generic vehicle identity, maintenance, and diagnostic data
- `Services/IDiagnosticAdapter.cs`: hardware/protocol boundary
- `Services/DemoDiagnosticAdapter.cs`: non-writing demo implementation
- `Services/ServiceWorkflow.cs`: inspect -> confirm -> execute -> verify workflow plus consumer guidance
- `Models/DiagnosticCapabilities.cs`: per-adapter feature declarations
- `Models/MaintenanceStatus.cs`: oil-level, oil-filter, leak-inspection, and waste-handling safety state
- `Models/ServiceInsightReport.cs`: safety, budget, greenhouse-gas, and audit-summary guidance
- `Models/VehicleCatalogEntry.cs` and `Services/VehicleCatalog.cs`: automatic model matching

A real adapter implementation would require independent compatibility validation, verified support for each operation, and explicit capability checks before any write. The reset path requires both a catalog match and adapter capability. Keep the consumer workflow limited to safe service information and scheduled maintenance; do not add immobilizer operations, arbitrary ECU coding, or forced DPF procedures.
