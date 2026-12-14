using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartClinic.Shared.Models;

public class Doctor
{
    [Key]
    public int DoctorId { get; set; }
    
    public int UserId { get; set; }
    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    public int SpecializationId { get; set; }
    [ForeignKey(nameof(SpecializationId))]
    public Specialization? Specialization { get; set; }

    public string AvailableDays { get; set; } = "Mon-Fri";
    public string TimeSlot { get; set; } = "09:00 AM - 05:00 PM";
    public bool IsActive { get; set; } = true;
}
