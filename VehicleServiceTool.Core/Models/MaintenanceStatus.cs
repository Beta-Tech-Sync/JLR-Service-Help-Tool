namespace VehicleServiceTool.Models;

public enum MaintenanceType
{
    OilChange,
    FilterReplacement,
    Inspection,
    BrakePads,
    Rotation,
    Other
}

public sealed record MaintenanceRecord(
    MaintenanceType Type,
    bool Completed,
    DateTime? CompletedDate,
    string? Notes)
{
    public bool IsConfirmed => Completed && CompletedDate.HasValue;
}