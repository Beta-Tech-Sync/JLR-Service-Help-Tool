# Universal Vehicle Service Reset Tool

A MAUI-based diagnostic tool for technicians to safely reset vehicle service codes after completing required maintenance. This tool supports multiple vehicle manufacturers and enforces a legal disclaimer workflow to prevent misuse.

## Features

- **Multi-Brand Support**: Works with Toyota, Honda, Ford, Chevrolet, BMW, Mercedes, Audi, Volkswagen, Nissan, Hyundai, and extensible for additional manufacturers
- **Service Code Reading**: Read active service codes for supported vehicles
- **Maintenance Tracking**: Record completed maintenance with dates and notes
- **Disclaimer Workflow**: Legal safety gate requiring technician acceptance before reset
- **Read-Only Demo Adapter**: Safe testing environment with demo vehicle support
- **Cross-Platform**: Built with .NET MAUI for desktop and mobile deployment

## Project Structure

```
VehicleServiceTool/                    # MAUI Application UI
├── Views/                              # XAML UI pages
├── App.xaml                           # Application entry point
└── MauiProgram.cs                     # MAUI configuration

VehicleServiceTool.Core/               # Shared Business Logic
├── Models/                            
│   ├── ServiceCode.cs                 # Service code with type enum
│   ├── MaintenanceRecord.cs           # Maintenance tracking
│   ├── VehicleIdentity.cs             # Vehicle identification
│   ├── SupportedVehicle.cs            # Vehicle catalog entry
│   ├── DiagnosticCapabilities.cs      # Adapter capability flags
│   └── ServiceDisclaimer.cs           # Legal disclaimer template
├── Services/
│   ├── IDiagnosticAdapter.cs          # Interface all adapters implement
│   ├── DemoDiagnosticAdapter.cs       # Read-only demo implementation
│   ├── VehicleSupportMatrix.cs        # Master vehicle support list
│   └── ServiceResetWorkflow.cs        # Core reset business logic

Tests/                                 # Unit Tests
└── ServiceResetWorkflowTests.cs       # Workflow and support matrix tests
```

## Architecture Overview

### Core Workflow (Consumer-First)

1. **Connect**: Initialize diagnostic adapter for the vehicle
2. **Inspect**: Read active service codes and maintenance history
3. **Confirm**: Technician verifies all maintenance was completed
4. **Accept**: Technician reviews and accepts legal disclaimer
5. **Execute**: Service codes are reset (only when all conditions met)
6. **Verify**: Confirm codes were cleared successfully

### IDiagnosticAdapter Interface

All vehicle adapters must implement:

```csharp
public interface IDiagnosticAdapter
{
    DiagnosticCapabilities SupportedCapabilities { get; }
    
    Task<VehicleIdentity?> ReadVehicleIdentityAsync();
    Task<IEnumerable<ServiceCode>> ReadActiveServiceCodesAsync();
    Task<IEnumerable<MaintenanceRecord>> ReadMaintenanceHistoryAsync();
    Task ResetServiceCodesAsync(bool disclaimerAccepted);
}
```

### Capability-Based Access Control

Adapters declare their capabilities via `DiagnosticCapabilities`:
- `ReadVehicleIdentity`: Can identify the vehicle
- `ReadServiceCodes`: Can read active fault codes
- `ReadMaintenanceData`: Can read maintenance history  
- `ResetServiceCodes`: Can reset codes (requires disclaimer + maintenance validation)

**Important**: The demo adapter is intentionally read-only and throws `NotSupportedException` for reset operations. This prevents accidental code resets in test environments.

### Reset Validation (ServiceResetWorkflow)

The workflow enforces **all** conditions before reset:

1. ✅ Vehicle is supported (in support matrix)
2. ✅ Adapter has `ResetServiceCodes` capability  
3. ✅ Technician has completed ALL maintenance
4. ✅ Technician has accepted the legal disclaimer
5. ✅ Adapter successfully processes the reset

If **any** condition fails, reset is rejected with a specific error message.

## Vehicle Support Matrix

Currently supported manufacturers:
- Universal Motors (Demo Vehicle - VIN prefix: `DEMO`)
- Toyota (VIN prefix: `1T`)
- Honda (VIN prefix: `1H`, `2H`)
- Ford (VIN prefix: `1F`)
- Chevrolet (VIN prefix: `1G`)
- BMW (VIN prefix: `WB`)
- Mercedes-Benz (VIN prefix: `WDB`)
- Audi (VIN prefix: `WAU`)
- Volkswagen (VIN prefix: `WVW`)
- Nissan (VIN prefix: `JN`)
- Hyundai (VIN prefix: `KMH`)

To add support for a new manufacturer, update `VehicleSupportMatrix.cs` with appropriate VIN prefix and vehicle models.

## Building the Project

### Prerequisites
- .NET SDK 10.0 or later
- MAUI workload installed: `dotnet workload install maui`

### Build Commands

```bash
# Build the solution
dotnet build

# Run tests
dotnet test

# Build MAUI application (requires MAUI workload)
dotnet build -f net10.0-windows
```

## Testing

Two test suites validate the core functionality:

1. **VehicleSupportMatrixTest**: Verifies all 10 manufacturers are registered with valid VIN prefixes
2. **DemoAdapterReadOnlyTest**: Confirms demo adapter enforces read-only restrictions

```bash
dotnet test Tests/VehicleServiceTool.Tests.csproj
```

All tests must pass before deploying changes.

## Implementing a Real Adapter

To add support for an actual diagnostic protocol (OBD-II, vendor-specific):

```csharp
public class OBDIIDiagnosticAdapter : IDiagnosticAdapter
{
    public DiagnosticCapabilities SupportedCapabilities 
        => DiagnosticCapabilities.FullAccess;
    
    public async Task<VehicleIdentity?> ReadVehicleIdentityAsync()
    {
        // Query VIN and vehicle data from OBD-II device
        // Return null if vehicle not identified
    }
    
    public async Task<IEnumerable<ServiceCode>> ReadActiveServiceCodesAsync()
    {
        // Read P0xxx codes from vehicle
        // Classify as Maintenance/Inspection/Diagnostic
    }
    
    public async Task<IEnumerable<MaintenanceRecord>> ReadMaintenanceHistoryAsync()
    {
        // Read vehicle service history (oil changes, filter replacements, etc)
        // Return maintenance already performed
    }
    
    public async Task ResetServiceCodesAsync(bool disclaimerAccepted)
    {
        // Send reset command only if disclaimerAccepted == true
        // Throw InvalidOperationException if reset fails
    }
}
```

## Legal Disclaimer

This tool requires technicians to accept a legal disclaimer before use. The disclaimer:

- Confirms all maintenance was completed
- States technician responsibility for vehicle condition
- Warns that improper use may cause vehicle damage
- Requires technician to accept liability

**The disclaimer template is non-negotiable and must be accepted for every reset operation.**

## Security Considerations

- **Read-Only by Default**: Demo adapter cannot reset codes
- **Capability Gating**: Each operation requires explicit capability check
- **Disclaimer Enforcement**: Reset is impossible without technician acceptance
- **No Forced Procedures**: Tool does not apply immobilizer, ECU coding, or DPF resets
- **Extensible Interface**: Adapters can add audit logging and compliance tracking

## Troubleshooting

### "Vehicle Not Supported"
- Verify VIN prefix matches an entry in `VehicleSupportMatrix`
- Add new manufacturer if vehicle is not in the list

### "Maintenance Not Completed"
- Ensure all maintenance records are marked as completed
- Each completed maintenance record must have a completion date

### "Disclaimer Not Accepted"
- User must review and explicitly accept the legal disclaimer
- Reset cannot proceed without acceptance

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

1. Add new vehicle to `VehicleSupportMatrix.cs` with correct VIN prefix
2. Implement `IDiagnosticAdapter` for your diagnostic protocol
3. Add unit tests in `Tests/ServiceResetWorkflowTests.cs`
4. Run `dotnet test` to verify no regressions
5. All tests must pass before pull request

---

**Last Updated**: Current Session  
**Version**: 1.0 (Universal Vehicle Service)  
**Status**: ✅ Build Passing | ✅ Tests Passing (2/2) | ✅ No JLR/Land Rover References
