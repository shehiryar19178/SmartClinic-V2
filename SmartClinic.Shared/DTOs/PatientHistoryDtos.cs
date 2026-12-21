namespace SmartClinic.Shared.DTOs;

public class PatientAssessmentHistoryDto
{
    public int AssessmentId { get; set; }
    public int PatientId { get; set; }
    public string SymptomsInput { get; set; } = string.Empty;
    public List<string> PossibleConditions { get; set; } = new();
    public string UrgencyLevel { get; set; } = "Low";
    public string RecommendedSpecialization { get; set; } = string.Empty;
    public List<string> GeneralRemedies { get; set; } = new();
    public DateTime CreatedAt { get; set; }

    // HITL Doctor Verification Fields
    public bool? IsDoctorVerifiedAccurate { get; set; }
    public string? DoctorFinalDiagnosis { get; set; }
    public string? FeedbackReason { get; set; }
    public string? DoctorNotes { get; set; }
    public DateTime? VerifiedAt { get; set; }

    // Linked Appointment Info (if booked)
    public int? LinkedAppointmentId { get; set; }
    public string? LinkedDoctorName { get; set; }
    public DateTime? LinkedAppointmentDate { get; set; }
    public string? LinkedAppointmentStatus { get; set; }
}

public class PatientAppointmentDto
{
    public int AppointmentId { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string SpecializationName { get; set; } = string.Empty;
    public string TimeSlot { get; set; } = string.Empty;
    public int? AssessmentId { get; set; }
    public string? SymptomsSummary { get; set; }
    public string? UrgencyLevel { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = "Scheduled";
}
