using System.ComponentModel.DataAnnotations;

namespace SmartClinic.Shared.DTOs;

public class RegisterDto
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;
}

public class RegisterDoctorDto
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public int SpecializationId { get; set; }

    [Required]
    public string LicenseNumber { get; set; } = string.Empty;

    [Required]
    public string ClinicName { get; set; } = string.Empty;

    public int YearsExperience { get; set; } = 1;
    public decimal ConsultationFeeUsd { get; set; } = 25m;
    public string AvailableDays { get; set; } = "Mon-Fri";
    public string TimeSlot { get; set; } = "09:00 AM - 05:00 PM";

    // Optional degree/license document upload (Base64 encoded)
    public string? DocumentFileName { get; set; }
    public string? DocumentBase64 { get; set; }
}

public class LoginDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string SubscriptionPlan { get; set; } = "Free";
    public string? VerificationStatus { get; set; } // For Doctors: "Pending", "Approved", "Rejected", "Suspended"
    public string? VerificationNotes { get; set; }
}
