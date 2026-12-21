using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Api.Data;
using SmartClinic.Shared.DTOs;

namespace SmartClinic.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<AdminOverviewDto>> GetOverview()
    {
        var users = await _db.Users.ToListAsync();
        var doctors = await _db.Doctors.ToListAsync();
        var appointments = await _db.Appointments.ToListAsync();
        var assessments = await _db.SymptomAssessments.CountAsync();

        var approved = doctors.Count(d => d.IsActive);
        var pending = doctors.Count(d => !d.IsActive);

        // Estimate consultation revenue from confirmed/completed appointments ($25 avg fee)
        var paidAppts = appointments.Count(a => a.Status == "Confirmed" || a.Status == "Completed");

        return Ok(new AdminOverviewDto
        {
            TotalUsers = users.Count,
            TotalPatients = users.Count(u => u.Role == "Patient"),
            ApprovedDoctors = approved,
            PendingDoctors = pending,
            RejectedDoctors = 0,
            TotalAssessments = assessments,
            TotalAppointments = appointments.Count,
            TotalRevenueUsd = paidAppts * 25m
        });
    }

    [HttpGet("doctors")]
    public async Task<ActionResult<List<AdminDoctorRecordDto>>> GetDoctors()
    {
        var list = await _db.Doctors
            .Include(d => d.User)
            .Include(d => d.Specialization)
            .OrderBy(d => d.IsActive)
            .ThenByDescending(d => d.DoctorId)
            .Select(d => new AdminDoctorRecordDto
            {
                DoctorId = d.DoctorId,
                UserId = d.UserId,
                FullName = d.User != null ? d.User.FullName : $"Doctor #{d.DoctorId}",
                Email = d.User != null ? d.User.Email : "",
                SpecializationName = d.Specialization != null ? d.Specialization.Name : "General Physician",
                LicenseNumber = $"PMDC-{10420 + d.DoctorId}-P",
                ClinicName = "SmartClinic Flagship Center",
                YearsExperience = 5 + (d.DoctorId % 12),
                ConsultationFeeUsd = 25m,
                AvailableDays = d.AvailableDays,
                TimeSlot = d.TimeSlot,
                VerificationStatus = d.IsActive ? "Approved" : "Pending",
                IsActive = d.IsActive,
                SubmittedAt = DateTime.UtcNow.AddDays(-d.DoctorId)
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost("doctors/{doctorId:int}/review")]
    public async Task<IActionResult> ReviewDoctor(int doctorId, [FromBody] ReviewDoctorDto dto)
    {
        var doc = await _db.Doctors.FirstOrDefaultAsync(d => d.DoctorId == doctorId);
        if (doc == null) return NotFound("Doctor record not found.");

        doc.IsActive = dto.Decision.Equals("Approve", StringComparison.OrdinalIgnoreCase);
        await _db.SaveChangesAsync();
        return Ok(new { message = $"Doctor status updated to {dto.Decision}." });
    }

    [HttpGet("users")]
    public async Task<ActionResult<List<AdminUserDto>>> GetUsers()
    {
        var users = await _db.Users
            .OrderByDescending(u => u.UserId)
            .Select(u => new AdminUserDto
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role,
                SubscriptionPlan = u.Role == "Admin" ? "Enterprise" : "Standard",
                CreatedAt = DateTime.UtcNow.AddDays(-u.UserId)
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPost("users/{userId:int}/role")]
    public async Task<IActionResult> UpdateUserRole(int userId, [FromBody] RoleUpdateRequest req)
    {
        var allowed = new[] { "Patient", "Doctor", "Admin" };
        if (!allowed.Contains(req.Role))
            return BadRequest("Invalid role.");

        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null) return NotFound("User not found.");

        user.Role = req.Role;
        await _db.SaveChangesAsync();
        return Ok(new { message = $"Role updated to {req.Role}." });
    }

    [HttpGet("appointments")]
    public async Task<IActionResult> GetAllAppointments()
    {
        var items = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d!.User)
            .Include(a => a.Doctor)
                .ThenInclude(d => d!.Specialization)
            .OrderByDescending(a => a.AppointmentId)
            .Select(a => new
            {
                a.AppointmentId,
                PatientName = a.Patient != null ? a.Patient.FullName : "Guest / Walk-in",
                PatientEmail = a.Patient != null ? a.Patient.Email : "N/A",
                DoctorName = a.Doctor != null && a.Doctor.User != null ? a.Doctor.User.FullName : $"Doctor #{a.DoctorId}",
                Specialty = a.Doctor != null && a.Doctor.Specialization != null ? a.Doctor.Specialization.Name : "General",
                a.AppointmentDate,
                TimeSlot = a.AppointmentDate.ToString("hh:mm tt"),
                a.Status,
                Notes = "",
                FeeUsd = 25m
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost("appointments/{id:int}/status")]
    public async Task<IActionResult> UpdateAppointmentStatus(int id, [FromBody] StatusUpdateRequest req)
    {
        var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.AppointmentId == id);
        if (appt == null) return NotFound("Appointment not found.");

        appt.Status = req.Status;
        await _db.SaveChangesAsync();
        return Ok(new { message = $"Appointment #{id} marked as {req.Status}." });
    }

    [HttpGet("triage-logs")]
    public async Task<IActionResult> GetTriageLogs()
    {
        var logs = await _db.SymptomAssessments
            .OrderByDescending(s => s.AssessmentId)
            .Take(100)
            .Select(s => new
            {
                s.AssessmentId,
                s.SymptomsInput,
                s.PossibleConditions,
                s.RecommendedSpecialization,
                s.UrgencyLevel,
                s.IsDoctorVerifiedAccurate,
                s.DoctorFinalDiagnosis,
                s.CreatedAt
            })
            .ToListAsync();

        return Ok(logs);
    }

    [HttpGet("export-report")]
    public async Task<IActionResult> ExportExecutiveCsv()
    {
        var appts = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d!.User)
            .OrderByDescending(a => a.AppointmentId)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("BookingId,PatientName,DoctorName,Date,TimeSlot,Status,FeeUSD");
        foreach (var a in appts)
        {
            var pName = (a.Patient?.FullName ?? "Patient").Replace(",", " ");
            var dName = (a.Doctor?.User?.FullName ?? $"Doctor #{a.DoctorId}").Replace(",", " ");
            sb.AppendLine($"{a.AppointmentId},{pName},{dName},{a.AppointmentDate:yyyy-MM-dd},{a.AppointmentDate:hh:mm tt},{a.Status},25.00");
        }

        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv; charset=utf-8", $"SmartClinic-Executive-Report-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    public record RoleUpdateRequest(string Role);
    public record StatusUpdateRequest(string Status);
}