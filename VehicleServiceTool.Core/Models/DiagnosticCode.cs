namespace VehicleServiceTool.Models;

public enum DiagnosticSeverity
{
    Information,
    Advisory,
    Warning,
    Critical
}

public sealed record DiagnosticCode(
    string System,
    string Code,
    string Description,
    DiagnosticSeverity Severity);
