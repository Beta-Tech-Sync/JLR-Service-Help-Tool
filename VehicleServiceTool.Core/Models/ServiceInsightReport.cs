namespace VehicleServiceTool.Models;

public sealed record ServiceInsightReport(
    string SafetySummary,
    string BudgetSummary,
    string EnvironmentalSummary,
    string AuditSummary,
    string RecommendedAction,
    bool ResetRecommended);
