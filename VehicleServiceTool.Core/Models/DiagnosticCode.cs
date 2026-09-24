namespace VehicleServiceTool.Models;

public sealed record ServiceCode(
    string System,
    string Code,
    string Description,
    ServiceCodeType CodeType)
{
}

public enum ServiceCodeType
{
    Maintenance,
    Inspection,
    Diagnostic,
    Other
}
