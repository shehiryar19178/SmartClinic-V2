using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartClinic.Shared.Models;

public class Appointment
{
    [Key]
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }
    [ForeignKey(nameof(PatientId))]
    public User? Patient { get; set; }

    public int DoctorId { get; set; }
    [ForeignKey(nameof(DoctorId))]
    public Doctor? Doctor { get; set; }

    public int? AssessmentId { get; set; }
    [ForeignKey(nameof(AssessmentId))]
    public SymptomAssessment? SymptomAssessment { get; set; }

    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled
}
