# Land Rover Service Tool

A consumer-friendly Android and Windows starter for supported Jaguar and Land Rover vehicles, including the 2013 Land Rover Discovery 4 3.0 V6 diesel.

## Current status

This first slice includes the MAUI UI, a layered diagnostic adapter contract, generic vehicle identity, a safe demo adapter, vehicle/fault read workflow, and a guarded service-reset workflow. The reset gate now requires an active adapter connection, an explicit `ResetServiceReminder` capability, a normal oil-level reading, confirmation that the oil filter was replaced, user confirmation that the service is complete, and a post-reset verification read that confirms the reminder is actually cleared. The demo adapter deliberately reports sensor values as unknown and service reset as unsupported; no ECU write is sent.

The app includes a local catalog seed for common Jaguar and Land Rover model lines. After the adapter reads the VIN and vehicle identity, the app automatically matches the vehicle without manual model selection. The catalog is a model-lookup aid, not proof of diagnostic support: "all models" requires verified protocol coverage per model year, engine, market, control module, and adapter. Unknown matches and unsupported capabilities remain unavailable.

The oil-level sensor can be read from the vehicle once the JLR adapter is implemented. An oil filter is generally not an electronically sensed component, so the app treats filter replacement as a deliberate maintenance confirmation rather than inventing a sensor reading. Unknown or contradictory readings must block reset.

## Prerequisites

- Windows 10/11
- Visual Studio 2022 with the .NET MAUI workload, or the matching .NET SDK and MAUI workloads
- Android SDK/emulator for Android builds
- A tested JLR-capable BLE or USB adapter for real vehicle work

## Run

Open `LandRoverServiceTool.csproj` in Visual Studio and choose either an Android emulator/device or a Windows target. Build before connecting to a vehicle.

## Architecture

- `Views/`: simple consumer workflow
- `Models/`: generic vehicle identity, maintenance, and diagnostic data
- `Services/IDiagnosticAdapter.cs`: hardware/protocol boundary
- `Services/DemoDiagnosticAdapter.cs`: non-writing demo implementation
- `Services/ServiceWorkflow.cs`: safety gate for service-reset writes
- `Models/DiagnosticCapabilities.cs`: per-adapter feature declarations
- `Models/MaintenanceStatus.cs`: oil-level, oil-filter, and service-completion safety state
- `Models/VehicleCatalogEntry.cs` and `Services/VehicleCatalog.cs`: automatic model matching

A real adapter implementation must be added behind `IDiagnosticAdapter`. It should identify Jaguar or Land Rover vehicles from the VIN, validate model/module compatibility, and explicitly report supported operations before any write. The reset path now requires an active connection, a catalog match, adapter capability, and a verified post-reset reread before success is reported. Do not add immobilizer operations, arbitrary ECU coding, or forced DPF procedures to the consumer workflow.
