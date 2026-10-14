# BETA Service Vehicle Tool v0.25

A consumer-focused web app for scheduled vehicle-service guidance. The ASP.NET Core Blazor interface uses a read-only demo adapter; no live vehicle diagnostic or reset operation is implemented.

## Run locally

Requires the .NET 10 SDK. No MAUI workload or vehicle adapter is required.

```bash
dotnet run --project VehicleServiceTool.csproj
```

Open the local URL printed by the application. Connect the demo adapter, inspect its sample vehicle data, and review the maintenance evidence checklist. This demo is not suitable for real-vehicle testing; do not connect it to a vehicle.

## Build and test

```bash
dotnet build VehicleServiceTool.csproj
dotnet test Tests/VehicleServiceTool.Tests.csproj
```

## Architecture

- `Components/`: Interactive Blazor web interface for connect → inspect → confirm → execute → verify.
- `VehicleServiceTool.Core/`: shared vehicle models, workflow, adapter contract, and catalog.
- `VehicleServiceTool.Core/Services/IDiagnosticAdapter.cs`: adapter boundary; operations require declared capabilities.
- `VehicleServiceTool.Core/Services/DemoDiagnosticAdapter.cs`: read-only sample adapter.
- `Tests/`: focused tests for workflow and adapter behavior.

The UI reports safety, affordability, waste handling, and maintenance evidence. A catalog match is a lookup aid only and does not prove diagnostic support. The demo adapter cannot write to a vehicle, and the web app does not provide real-vehicle connection instructions. Vehicle writes must remain unavailable unless independently validated adapters and explicit safety controls are implemented.

Keep work limited to safe scheduled maintenance guidance. Do not add immobilizer operations, arbitrary ECU coding, or forced DPF procedures.
