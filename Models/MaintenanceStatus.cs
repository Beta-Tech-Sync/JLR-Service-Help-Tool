namespace LandRoverServiceTool.Models;

public enum OilLevelState
{
    Unknown,
    Low,
    Normal,
    High
}

public enum OilFilterState
{
    Unknown,
    NotConfirmed,
    Replaced
}

public sealed record MaintenanceStatus(
    OilLevelState OilLevel,
    OilFilterState OilFilter,
    bool ServiceWorkConfirmed)
{
    public bool IsResetReady =>
        OilLevel == OilLevelState.Normal &&
        OilFilter == OilFilterState.Replaced &&
        ServiceWorkConfirmed;
}