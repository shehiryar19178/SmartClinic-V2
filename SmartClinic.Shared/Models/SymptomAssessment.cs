using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartClinic.Shared.Models;

public class SymptomAssessment
{
    [Key]
    public int AssessmentId { get; set; }

    public int PatientId { get; set; }
    [ForeignKey(nameof(PatientId))]
    public User? Patient { get; set; }

    [Required]
    public string SymptomsInput { get; set; } = string.Empty;
    public string PossibleConditions { get; set; } = string.Empty;
    public string UrgencyLevel { get; set; } = "Low"; // Low, Moderate, High, Emergency
    public string RecommendedSpecialization { get; set; } = string.Empty;
    public string GeneralRemedies { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Human-in-the-Loop (HITL) Clinical Audit Fields
    public bool? IsDoctorVerifiedAccurate { get; set; }
    public string? DoctorFinalDiagnosis { get; set; }
    public string? FeedbackReason { get; set; } // e.g., Correct Diagnosis, Wrong Specialty, Missed Red Flag, Urgency Adjustment
    public string? DoctorNotes { get; set; }
    public DateTime? VerifiedAt { get; set; }
}
