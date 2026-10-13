# BETA Service Vehicle Tool v0.25

A beta MAUI application for consumer vehicle-service guidance. Its demo adapter is read-only; no live vehicle diagnostic or reset operation is implemented.

## Features

- **Vehicle records**: Retain vehicle identity and service information while omitting brand names from consumer-facing displays and documents
- **Service Code Reading**: Adapter contract only; no live vehicle adapter is implemented
- **Maintenance Checklist**: Track oil-level, oil-filter, leak-inspection, service-completion, and waste-oil evidence
- **Read-Only Demo Adapter**: Simulated identity and maintenance data; it does not connect to a vehicle
- **Cross-Platform**: Built with .NET MAUI for desktop and mobile deployment

## Project Structure

```
VehicleServiceTool.csproj              # .NET MAUI application
VehicleServiceTool.Core/               # Shared models and service workflow
├── Models/                            # Identity, maintenance, capabilities, and diagnostics
└── Services/                          # IDiagnosticAdapter, demo adapter, workflow, and catalog
Tests/VehicleServiceTool.Tests.csproj  # Focused tests referencing the Core project
```

## Architecture Overview

### Core Workflow (Consumer-First)

1. **Connect**: Connect the demo adapter (simulated; no vehicle connection is implemented).
2. **Inspect**: Read the demo identity, fault information, and maintenance status.
3. **Confirm**: Review the maintenance evidence checklist and confirm service work.
4. **Execute**: The workflow only calls a reset when capability, catalog, and maintenance checks pass; the demo adapter refuses all writes.
5. **Verify**: Read back and confirm any result before treating an operation as complete. Live operation and post-reset read-back are not implemented here.

### IDiagnosticAdapter Interface

The current adapter contract is:

```csharp
public interface IDiagnosticAdapter
{
    bool IsConnected { get; }
    DiagnosticCapabilities Capabilities { get; }

    Task ConnectAsync(CancellationToken cancellationToken = default);
    Task<VehicleIdentity> ReadVehicleAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DiagnosticCode>> ReadFaultsAsync(CancellationToken cancellationToken = default);
    Task<MaintenanceStatus> ReadMaintenanceStatusAsync(CancellationToken cancellationToken = default);
    Task<bool> ResetServiceReminderAsync(CancellationToken cancellationToken = default);
}
```

### Capability-Based Access Control

Adapters declare their capabilities through `DiagnosticCapabilities`:
- `ReadVehicleIdentity`: Can identify the vehicle
- `ReadServiceCodes`: Can read active fault codes
- `ReadMaintenanceData`: Can read maintenance history  
- `ResetServiceCodes`: Declares reset support; `ServiceWorkflow` checks this before calling the adapter

**Important**: The demo adapter declares `DiagnosticCapabilities.ReadOnly` and throws `NotSupportedException` for reset operations. No live diagnostic adapter is implemented; do not connect the demo to a vehicle or treat it as validated for vehicle use.

### Reset Validation (`ServiceWorkflow`)

The current workflow checks:

1. Adapter is connected.
2. Adapter declares the `ResetServiceCodes` capability.
3. A verified vehicle-catalog match is supplied.
4. `MaintenanceStatus.IsResetReady` confirms required maintenance evidence, including normal oil level, confirmed oil-filter replacement, passed leak inspection, completed service work, and safe waste-oil handling.

The workflow does not implement a disclaimer-acceptance parameter or independently validated real-vehicle controls. The included demo adapter remains read-only, so no reset is available in this application.

## Vehicle Lookup Profiles

The lookup catalog retains selected vehicle records from 2010-2016, including SUV and sedan profiles with V6 or V8 engine-family labels. Manufacturer names are not displayed in consumer-facing records. These are lookup profiles only, not a certified support list: model year, engine, market, control module, and adapter compatibility must be independently verified. The app does not persist a vehicle log to disk yet, and VINs should be treated as sensitive data.

## Building the Project

### Prerequisites
- .NET SDK 10.0.400 (pinned in `global.json`)
- Windows and the `maui-windows` workload for the app build used by CI

### Build Commands

```bash
# Build the MAUI app
dotnet build ./VehicleServiceTool.csproj --configuration Debug

# Run the focused core tests
dotnet test ./Tests/VehicleServiceTool.Tests.csproj --configuration Debug
```

## Testing

Focused tests validate the core functionality:

1. **VehicleCatalog tests**: Check selected V6/V8 profile matching and reject unknown engine/year data
2. **Workflow tests**: Confirm capability gating, checklist validation, and demo read-only behavior

```bash
dotnet test Tests/VehicleServiceTool.Tests.csproj
```

All tests must pass before deploying changes.

## Adapter Development Status

This repository defines an adapter boundary but does not provide a real-vehicle adapter. Do not wire an adapter directly to a vehicle or enable write capabilities based on a catalog match alone. Vehicle writes must remain disabled unless an independently validated adapter and explicit safety controls are implemented, with operation-specific capability checks and tests. Keep the demo adapter non-writing.

## Safety Boundaries

- Keep vehicle writes behind `IDiagnosticAdapter` and require explicit capability checks.
- Preserve the consumer-first connect → inspect → confirm → execute → verify workflow.
- Do not add immobilizer operations, arbitrary ECU coding, or forced DPF procedures.
- Do not present unverified service steps as certified.

## Security Considerations

- **Read-Only by Default**: Demo adapter cannot reset codes
- **Capability Gating**: Each operation requires explicit capability check
- **No Live Vehicle Access**: The demo adapter returns simulated data and refuses writes
- **No Forced Procedures**: Tool does not apply immobilizer, ECU coding, or DPF resets
- **Extensible Interface**: Adapters can add audit logging and compliance tracking

## Troubleshooting

### "Vehicle Not Supported"
- Verify the profile, year, engine family, market, control module, and adapter
- Treat a profile match as a lookup hint only, not confirmation of diagnostic support

### "Maintenance Not Completed"
- Confirm the oil level is normal, filter replacement is confirmed, the leak inspection passed, service work is confirmed, and waste oil was handled safely.

### "Operation Not Supported"
- Adapter does not have required capability
- Demo adapter is intentionally read-only for testing

## Future Enhancements

- Real OBD-II protocol support
- Multi-language disclaimer templates
- Audit logging and compliance tracking
- Integration with vehicle registration databases
- Mobile app distribution (iOS/Android)
- Web-based dashboard for fleet management

## License

See LICENSE file for details.

## Contributing

1. Review the current catalog and adapter contract in `VehicleServiceTool.Core/`.
2. Add focused tests in `Tests/` for changed workflow behavior.
3. Run `dotnet build ./VehicleServiceTool.csproj` and `dotnet test ./Tests/VehicleServiceTool.Tests.csproj`.
4. Keep any future vehicle writes disabled unless an independently validated adapter and explicit safety controls are in place.

---

**Last Updated**: Current Session  
**Version**: 0.25 (Beta)
**Status**: Core tests run separately; the MAUI app requires the matching workload, and the demo adapter is read-only.
