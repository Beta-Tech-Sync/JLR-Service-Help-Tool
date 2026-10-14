# BETA Service Vehicle Tool v0.25

This is the architecture and development guide for the browser-based vehicle service companion. It uses ASP.NET Core Blazor and the .NET 10 SDK. The demo adapter is read-only and no live vehicle adapter is implemented.

## Consumer-first workflow

1. **Connect** to the in-app demo adapter.
2. **Inspect** sample vehicle identity, service codes, and maintenance data.
3. **Confirm** service evidence, including oil-filter replacement, leak inspection, and responsible waste handling.
4. **Execute** is unavailable in the demo. Vehicle writes require an independently validated adapter, explicit capability checks, and safety controls.
5. **Verify** any future operation by inspecting the result; this capability is not implemented in the demo.

The interface includes safety, affordability, environmental, and audit-summary guidance. A vehicle catalog match is a lookup aid, not proof of diagnostic compatibility. The demo is not for real-vehicle testing.

## Project structure

```text
Components/                    Blazor interface and layout
VehicleServiceTool.Core/       Shared models and service workflow
  Models/
  Services/
Tests/                         Core workflow tests
wwwroot/                       Web styles and static assets
Program.cs                     ASP.NET Core startup and dependency registration
VehicleServiceTool.csproj      Web application project
```

## Build, run, and test

Requires the .NET 10 SDK; no platform workload is needed.

```bash
dotnet build VehicleServiceTool.csproj
dotnet run --project VehicleServiceTool.csproj
dotnet test Tests/VehicleServiceTool.Tests.csproj
```

## Safety boundaries

- Keep all vehicle operations behind `IDiagnosticAdapter` and enforce its declared capabilities.
- The registered demo adapter is non-writing; keep vehicle writes disabled until independent validation and explicit safety controls exist.
- Do not instruct users to connect this demo to a vehicle or treat it as suitable for live testing.
- Do not add immobilizer operations, arbitrary ECU coding, or forced DPF procedures.
