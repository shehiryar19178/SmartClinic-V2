using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartClinic.Api.Data;
using SmartClinic.Api.Services;
using SmartClinic.Shared.DTOs;
using SmartClinic.Shared.Models;

namespace SmartClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TriageController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IAITriageService _aiService;

    public TriageController(AppDbContext db, IAITriageService aiService)
    {
        _db = db;
        _aiService = aiService;
    }

    [HttpPost("analyze")]
    public async Task<ActionResult<TriageResultDto>> Analyze([FromBody] TriageRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Symptoms))
            return BadRequest("Symptoms cannot be empty.");

        var validSpecs = await _db.Specializations.Select(s => s.Name).ToListAsync();
        var aiResult = await _aiService.AnalyzeSymptomsAsync(request.Symptoms, validSpecs);

        var assessment = new SymptomAssessment
        {
            PatientId = request.PatientId > 0 ? request.PatientId : 1,
            SymptomsInput = request.Symptoms,
            PossibleConditions = JsonSerializer.Serialize(aiResult.PossibleConditions),
            UrgencyLevel = aiResult.UrgencyLevel,
            RecommendedSpecialization = aiResult.RecommendedSpecialization,
            GeneralRemedies = JsonSerializer.Serialize(aiResult.GeneralRemedies),
            CreatedAt = DateTime.UtcNow
        };

        _db.SymptomAssessments.Add(assessment);
        await _db.SaveChangesAsync();

        var targetSpecs = aiResult.RecommendedSpecialization
            .Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => s.ToLower())
            .ToList();

        var doctors = await _db.Doctors
            .Include(d => d.User)
            .Include(d => d.Specialization)
            .Where(d => d.IsActive && (
                targetSpecs.Contains(d.Specialization!.Name.ToLower()) ||
                d.Specialization!.Name.ToLower() == aiResult.RecommendedSpecialization.ToLower()
            ))
            .Select(d => new DoctorSummaryDto
            {
                DoctorId = d.DoctorId,
                DoctorName = d.User!.FullName,
                SpecializationName = d.Specialization!.Name,
                AvailableDays = d.AvailableDays,
                TimeSlot = d.TimeSlot
            })
            .ToListAsync();

        return Ok(new TriageResultDto
        {
            AssessmentId = assessment.AssessmentId,
            AiAnalysis = aiResult,
            RecommendedDoctors = doctors
        });
    }
}
