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
    public bool IsActive { get; set; } = false;

    // Real-world Verification Fields
    public string LicenseNumber { get; set; } = string.Empty; // e.g., PMC-78412-P
    public string ClinicName { get; set; } = "Smart Clinic Main Campus";
    public int YearsExperience { get; set; } = 3;
    public decimal ConsultationFeeUsd { get; set; } = 25m;
    public string VerificationStatus { get; set; } = "Pending"; // "Pending", "Approved", "Rejected", "Suspended"
    public string? DocumentFileName { get; set; }
    public string? DocumentStoredPath { get; set; }
    public string? VerificationNotes { get; set; }
    public int? VerifiedByAdminId { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}
