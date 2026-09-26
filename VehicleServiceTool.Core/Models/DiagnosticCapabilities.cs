namespace VehicleServiceTool.Models;

public sealed record DiagnosticCapabilities(
    bool ReadVehicleIdentity,
    bool ReadServiceCodes,
    bool ReadMaintenanceData,
    bool ResetServiceCodes)
{
    public bool ResetServiceReminder => ResetServiceCodes;

    public static DiagnosticCapabilities None { get; } = new(false, false, false, false);
    public static DiagnosticCapabilities ReadOnly { get; } = new(true, true, true, false);
    public static DiagnosticCapabilities FullAccess { get; } = new(true, true, true, true);
}