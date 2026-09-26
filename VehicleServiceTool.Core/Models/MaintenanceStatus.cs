namespace VehicleServiceTool.Models;

public enum OilLevelStatus
{
    Unknown,
    Low,
    Normal,
    High
}

public enum ServiceEvidenceStatus
{
    Unknown,
    NotConfirmed,
    Confirmed
}

public sealed record MaintenanceStatus(
    OilLevelStatus OilLevel,
    ServiceEvidenceStatus OilFilter,
    bool ServiceWorkConfirmed,
    bool LeakInspectionPassed,
    bool WasteOilHandledSafely,
    bool OldPartsRecycled)
{
    public bool HasSafetyEvidence =>
        OilLevel == OilLevelStatus.Normal &&
        OilFilter == ServiceEvidenceStatus.Confirmed &&
        LeakInspectionPassed;

    public bool HasEnvironmentalEvidence => WasteOilHandledSafely;

    public bool IsResetReady => HasSafetyEvidence && ServiceWorkConfirmed && HasEnvironmentalEvidence;
}
