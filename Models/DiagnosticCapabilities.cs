namespace LandRoverServiceTool.Models;

public sealed record DiagnosticCapabilities(
    bool ReadVehicleIdentity,
    bool ReadFaults,
    bool ReadOilLevel,
    bool ResetServiceReminder)
{
    public static DiagnosticCapabilities None { get; } = new(false, false, false, false);
}