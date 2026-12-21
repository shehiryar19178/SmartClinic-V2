using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartClinic.Shared.Models;

public class DoctorReview
{
    [Key]
    public int ReviewId { get; set; }

    public int DoctorId { get; set; }
    [ForeignKey(nameof(DoctorId))]
    public Doctor? Doctor { get; set; }

    public int PatientId { get; set; }
    [ForeignKey(nameof(PatientId))]
    public User? Patient { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
