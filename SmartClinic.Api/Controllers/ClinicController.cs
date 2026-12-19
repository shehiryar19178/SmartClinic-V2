using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Api.Data;
using SmartClinic.Shared.DTOs;
using SmartClinic.Shared.Models;

namespace SmartClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClinicController : ControllerBase
{
    private readonly AppDbContext _db;

    public ClinicController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("doctors")]
    public async Task<ActionResult<List<DoctorSummaryDto>>> GetDoctors()
    {
        var doctors = await _db.Doctors
            .Include(d => d.User)
            .Include(d => d.Specialization)
            .Where(d => d.IsActive)
            .Select(d => new DoctorSummaryDto
            {
                DoctorId = d.DoctorId,
                DoctorName = d.User!.FullName,
                SpecializationName = d.Specialization!.Name,
                AvailableDays = d.AvailableDays,
                TimeSlot = d.TimeSlot
            })
            .ToListAsync();

        return Ok(doctors);
    }

    [HttpPost("appointments")]
    public async Task<ActionResult> BookAppointment([FromBody] BookAppointmentDto dto)
    {
        var appointment = new Appointment
        {
            PatientId = dto.PatientId > 0 ? dto.PatientId : 1,
            DoctorId = dto.DoctorId,
            AssessmentId = dto.AssessmentId,
            AppointmentDate = dto.AppointmentDate == default
                ? DateTime.UtcNow.AddDays(1)
                : DateTime.SpecifyKind(dto.AppointmentDate, DateTimeKind.Utc),
            Status = "Scheduled"
        };

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Appointment booked successfully!", appointmentId = appointment.AppointmentId });
    }

    [HttpGet("appointments")]
    public async Task<ActionResult<List<Appointment>>> GetAllAppointments()
    {
        var list = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d!.User)
            .Include(a => a.Doctor).ThenInclude(d => d!.Specialization)
            .Include(a => a.SymptomAssessment)
            .OrderByDescending(a => a.AppointmentId)
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost("verify-assessment/{assessmentId}")]
    public async Task<ActionResult> VerifyAssessment(int assessmentId, [FromBody] AuditAssessmentDto dto)
    {
        var assessment = await _db.SymptomAssessments.FindAsync(assessmentId);
        if (assessment == null) return NotFound(new { message = "Assessment not found." });

        assessment.IsDoctorVerifiedAccurate = dto.IsAccurate;
        assessment.DoctorFinalDiagnosis = dto.DoctorFinalDiagnosis;
        assessment.FeedbackReason = dto.FeedbackReason;
        assessment.DoctorNotes = dto.DoctorNotes;
        assessment.VerifiedAt = DateTime.UtcNow;

        var appointment = await _db.Appointments.FirstOrDefaultAsync(a => a.AssessmentId == assessmentId);
        if (appointment != null) appointment.Status = "Completed";

        await _db.SaveChangesAsync();
        return Ok(new { message = "Clinical audit saved.", verifiedAt = assessment.VerifiedAt });
    }

    [HttpGet("analytics")]
    public async Task<ActionResult<AuditAnalyticsDto>> GetAuditAnalytics()
    {
        var all = await _db.SymptomAssessments.ToListAsync();
        var audited = all.Where(a => a.IsDoctorVerifiedAccurate.HasValue).ToList();
        var accurate = audited.Count(a => a.IsDoctorVerifiedAccurate == true);
        var needsReview = audited.Count(a => a.IsDoctorVerifiedAccurate == false);

        var avgMinutes = audited
            .Where(a => a.VerifiedAt.HasValue)
            .Select(a => (a.VerifiedAt!.Value - a.CreatedAt).TotalMinutes)
            .DefaultIfEmpty(0)
            .Average();

        var reasonCounts = audited
            .Where(a => !string.IsNullOrWhiteSpace(a.FeedbackReason))
            .GroupBy(a => a.FeedbackReason!.Trim())
            .ToDictionary(g => g.Key, g => g.Count());

        return Ok(new AuditAnalyticsDto
        {
            TotalAssessments = all.Count,
            AuditedCount = audited.Count,
            AccurateCount = accurate,
            NeedsReviewCount = needsReview,
            AccuracyPercent = audited.Count > 0 ? Math.Round((double)accurate / audited.Count * 100, 1) : 0,
            AvgReviewMinutes = Math.Round(avgMinutes, 1),
            DiscrepancyReasons = reasonCounts
        });
    }

    [HttpGet("audit-export")]
    public async Task<IActionResult> ExportAuditedCases([FromQuery] bool onlyFlagged = false)
    {
        var query = _db.SymptomAssessments
            .Where(a => a.IsDoctorVerifiedAccurate.HasValue);

        if (onlyFlagged)
            query = query.Where(a => a.IsDoctorVerifiedAccurate == false);

        var cases = await query
            .OrderByDescending(a => a.VerifiedAt ?? a.CreatedAt)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("AssessmentId,SymptomsInput,PossibleConditions,RecommendedSpecialization,UrgencyLevel,IsDoctorVerifiedAccurate,DoctorFinalDiagnosis,FeedbackReason,DoctorNotes,CreatedAt,VerifiedAt");

        foreach (var a in cases)
        {
            sb.AppendLine(string.Join(",",
                CsvEscape(a.AssessmentId.ToString()),
                CsvEscape(a.SymptomsInput),
                CsvEscape(a.PossibleConditions),
                CsvEscape(a.RecommendedSpecialization),
                CsvEscape(a.UrgencyLevel),
                CsvEscape(a.IsDoctorVerifiedAccurate?.ToString()),
                CsvEscape(a.DoctorFinalDiagnosis),
                CsvEscape(a.FeedbackReason),
                CsvEscape(a.DoctorNotes),
                CsvEscape(a.CreatedAt.ToString("o")),
                CsvEscape(a.VerifiedAt?.ToString("o"))
            ));
        }

        var fileName = onlyFlagged ? "flagged-cases-audit.csv" : "all-audited-cases.csv";
        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv; charset=utf-8", fileName);
    }

    private static string CsvEscape(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}

