# Start here

The BETA Service Vehicle Tool is a browser-based .NET 10 Blazor app for safe scheduled-maintenance guidance. Its demo adapter is read-only and the app is not validated for real-vehicle use.

## Quick start

```bash
dotnet run --project VehicleServiceTool.csproj
```

Open the local address printed in the terminal. Use the page to connect the demo adapter, inspect sample vehicle data, and complete the maintenance evidence checklist.

```bash
dotnet build VehicleServiceTool.csproj
dotnet test Tests/VehicleServiceTool.Tests.csproj
```

## Project structure

- `Components/`: Blazor web UI.
- `VehicleServiceTool.Core/`: adapter contract and service workflow.
- `Tests/`: core workflow tests.
- `wwwroot/`: browser styles.

The demo adapter cannot write to a vehicle. Do not connect it to a vehicle or treat it as a real-vehicle testing tool. Any future vehicle writes require independent adapter validation and explicit safety controls.
