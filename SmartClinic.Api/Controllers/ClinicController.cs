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
            AppointmentDate = dto.AppointmentDate == default ? DateTime.UtcNow.AddDays(1) : dto.AppointmentDate,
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
    public async Task<ActionResult> VerifyAssessment(int assessmentId, [FromQuery] bool isAccurate)
    {
        var assessment = await _db.SymptomAssessments.FindAsync(assessmentId);
        if (assessment == null) return NotFound();

        assessment.IsDoctorVerifiedAccurate = isAccurate;

        var appointment = await _db.Appointments.FirstOrDefaultAsync(a => a.AssessmentId == assessmentId);
        if (appointment != null) appointment.Status = "Completed";

        await _db.SaveChangesAsync();
        return Ok(new { message = "Verification saved." });
    }
}
