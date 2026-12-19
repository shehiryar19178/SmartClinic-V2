namespace SmartClinic.Shared.DTOs;

public class TriageRequestDto
{
    public int PatientId { get; set; } = 1;
    public string Symptoms { get; set; } = string.Empty;
    public string Language { get; set; } = "en";
}

public class GeminiTriageResponseDto
{
    public string ClinicalAnswer { get; set; } = string.Empty;
    public string Disclaimer { get; set; } = string.Empty;
    public string Mode { get; set; } = string.Empty;
    public List<string> RecognizedSymptoms { get; set; } = new();
    public List<string> PossibleConditions { get; set; } = new();
    public List<string> PossibleConditionsUrdu { get; set; } = new();
    public string UrgencyLevel { get; set; } = "Low";
    public string RecommendedSpecialization { get; set; } = "General Physician";
    public List<string> GeneralRemedies { get; set; } = new();
    public List<string> GeneralRemediesUrdu { get; set; } = new();
    public List<string> FollowUpQuestions { get; set; } = new();
    public List<string> Sources { get; set; } = new();
}

public class TriageResultDto
{
    public int AssessmentId { get; set; }
    public GeminiTriageResponseDto AiAnalysis { get; set; } = new();
    public List<DoctorSummaryDto> RecommendedDoctors { get; set; } = new();
}

public class DoctorSummaryDto
{
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string SpecializationName { get; set; } = string.Empty;
    public string AvailableDays { get; set; } = string.Empty;
    public string TimeSlot { get; set; } = string.Empty;
}

public class BookAppointmentDto
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public int AssessmentId { get; set; }
    public DateTime AppointmentDate { get; set; }
}
