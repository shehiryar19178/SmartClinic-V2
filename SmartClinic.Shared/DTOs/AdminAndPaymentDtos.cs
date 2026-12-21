namespace SmartClinic.Shared.DTOs;

public class AdminOverviewDto
{
    public int TotalUsers { get; set; }
    public int TotalPatients { get; set; }
    public int ApprovedDoctors { get; set; }
    public int PendingDoctors { get; set; }
    public int RejectedDoctors { get; set; }
    public int TotalAssessments { get; set; }
    public int TotalAppointments { get; set; }
    public decimal TotalRevenueUsd { get; set; }
}

public class AdminDoctorRecordDto
{
    public int DoctorId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SpecializationName { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string ClinicName { get; set; } = string.Empty;
    public int YearsExperience { get; set; }
    public decimal ConsultationFeeUsd { get; set; }
    public string AvailableDays { get; set; } = string.Empty;
    public string TimeSlot { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = "Pending";
    public bool IsActive { get; set; }
    public string? DocumentFileName { get; set; }
    public bool HasDocument { get; set; }
    public string? VerificationNotes { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime? VerifiedAt { get; set; }
}

public class ReviewDoctorDto
{
    public string Decision { get; set; } = "Approve"; // "Approve", "Reject", "Suspend"
    public string? Notes { get; set; }
}

public class AdminUserDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string SubscriptionPlan { get; set; } = "Free";
    public DateTime CreatedAt { get; set; }
}

public class CreateCheckoutDto
{
    public string PlanName { get; set; } = "Pro"; // "Pro", "Clinic"
}

public class CheckoutResultDto
{
    public int TransactionId { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? RedirectUrl { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public decimal AmountUsd { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class PaymentRecordDto
{
    public int TransactionId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public decimal AmountUsd { get; set; }
    public string Currency { get; set; } = "USD";
    public string Provider { get; set; } = string.Empty;
    public string ProviderSessionId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}
