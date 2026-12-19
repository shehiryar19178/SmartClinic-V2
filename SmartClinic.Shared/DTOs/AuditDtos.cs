namespace SmartClinic.Shared.DTOs;

public class AuditAssessmentDto
{
    public bool IsAccurate { get; set; }
    public string? DoctorFinalDiagnosis { get; set; }
    public string? FeedbackReason { get; set; }
    public string? DoctorNotes { get; set; }
}

public class AuditAnalyticsDto
{
    public int TotalAssessments { get; set; }
    public int AuditedCount { get; set; }
    public int AccurateCount { get; set; }
    public int NeedsReviewCount { get; set; }
    public double AccuracyPercent { get; set; }
    public double AvgReviewMinutes { get; set; }
    public Dictionary<string, int> DiscrepancyReasons { get; set; } = new();
}
