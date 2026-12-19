using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using SmartClinic.Shared.DTOs;

namespace SmartClinic.Api.Services;

public interface IAITriageService
{
    Task<GeminiTriageResponseDto> AnalyzeSymptomsAsync(string symptoms, List<string> validSpecializations);
}

public class AITriageService : IAITriageService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    private readonly ILogger<AITriageService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public AITriageService(HttpClient httpClient, IConfiguration config, ILogger<AITriageService> logger)
    {
        _httpClient = httpClient;
        _config = config;
        _logger = logger;

        var timeoutSeconds = _config.GetValue<int>("AI:TimeoutSeconds", 60);
        _httpClient.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
    }

    public async Task<GeminiTriageResponseDto> AnalyzeSymptomsAsync(string symptoms, List<string> validSpecializations)
    {
        var pythonApiUrl = _config["AI:PythonRagEndpoint"] ?? "http://localhost:8000/api/v1/chat";

        try
        {
            var payload = new
            {
                message = symptoms,
                patient_id = "smartclinic-patient-1",
                session_id = "smartclinic-session"
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync(pythonApiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var rag = JsonSerializer.Deserialize<PythonRagResponse>(json, JsonOptions);

                if (rag != null)
                {
                    var topScore = rag.Candidates.FirstOrDefault()?.ConfidenceScore ?? 0;

                    var conditions = rag.Candidates
                        .Select(c => $"{c.Disease} (score {c.ConfidenceScore:0.00}) — {c.RecommendedSpecialty}")
                        .ToList();

                    if (conditions.Count == 0)
                        conditions.Add("No close dataset match — General Clinical Evaluation Recommended");

                    var recognized = rag.RecognizedSymptoms
                        .Where(s => !s.Negated)
                        .Select(s => s.Name.Replace("_", " "))
                        .ToList();

                    var urgency = rag.RequiresUrgentCare || rag.SafetyFlags.Count > 0
                        ? "Emergency"
                        : (topScore >= 0.45 ? "Moderate" : "Low");

                    var rawSpecialty = string.IsNullOrWhiteSpace(rag.RecommendedSpecialty)
                        ? "General Physician"
                        : rag.RecommendedSpecialty.Trim();

                    var matchedParts = rawSpecialty
                        .Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Where(part => validSpecializations.Contains(part, StringComparer.OrdinalIgnoreCase))
                        .ToList();

                    var finalSpecialty = matchedParts.Count > 0
                        ? string.Join(" / ", matchedParts)
                        : "General Physician";

                    var (remedies, followUps) = ParseAnswerSections(rag.Answer);

                    return new GeminiTriageResponseDto
                    {
                        ClinicalAnswer = rag.Answer,
                        Disclaimer = string.IsNullOrWhiteSpace(rag.Disclaimer)
                            ? "This information comes from an educational dataset. Please consult a qualified healthcare professional."
                            : rag.Disclaimer,
                        Mode = rag.Mode,
                        RecognizedSymptoms = recognized,
                        PossibleConditions = conditions,
                        UrgencyLevel = urgency,
                        RecommendedSpecialization = finalSpecialty,
                        GeneralRemedies = remedies,
                        FollowUpQuestions = followUps,
                        Sources = rag.Sources
                    };
                }
            }
            else
            {
                _logger.LogWarning("RAG server returned HTTP {StatusCode}.", (int)response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("External RAG Server unreachable at {Url}. Details: {Message}", pythonApiUrl, ex.Message);
        }

        return new GeminiTriageResponseDto
        {
            ClinicalAnswer = "Unable to reach the FastAPI RAG engine at http://localhost:8000/api/v1/chat. Please ensure Docker container health-assistant-api is running.",
            Disclaimer = "Offline fallback active.",
            PossibleConditions = new List<string> { "RAG Service Offline" },
            UrgencyLevel = "Low",
            RecommendedSpecialization = "General Physician",
            GeneralRemedies = new List<string> { "Verify Docker container health-assistant-api is running on port 8000." }
        };
    }

    private static (List<string> Remedies, List<string> FollowUps) ParseAnswerSections(string answer)
    {
        var remedies = new List<string>();
        var followUps = new List<string>();

        if (string.IsNullOrWhiteSpace(answer))
            return (remedies, followUps);

        var lines = answer.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var inPrecautions = false;

        foreach (var line in lines)
        {
            if (line.StartsWith("Precautions", StringComparison.OrdinalIgnoreCase))
            {
                inPrecautions = true;
                continue;
            }

            if (line.StartsWith("Questions that could help", StringComparison.OrdinalIgnoreCase))
            {
                inPrecautions = false;
                var idx = line.IndexOf(':');
                if (idx >= 0 && idx + 1 < line.Length)
                {
                    var qPart = line[(idx + 1)..].Trim();
                    if (!string.IsNullOrWhiteSpace(qPart))
                        followUps.Add(qPart);
                }
                continue;
            }

            if (inPrecautions)
            {
                var cleaned = Regex.Replace(line, @"^[\d\.\-\*\•]+\s*", "").Trim();
                if (!string.IsNullOrWhiteSpace(cleaned))
                    remedies.Add(cleaned);
            }
        }

        return (remedies, followUps);
    }

    private sealed class PythonRagResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("disclaimer")]
        public string Disclaimer { get; set; } = string.Empty;

        [JsonPropertyName("mode")]
        public string Mode { get; set; } = string.Empty;

        [JsonPropertyName("candidates")]
        public List<PythonCandidate> Candidates { get; set; } = new();

        [JsonPropertyName("recommended_specialty")]
        public string RecommendedSpecialty { get; set; } = "General Physician";

        [JsonPropertyName("recognized_symptoms")]
        public List<PythonSymptom> RecognizedSymptoms { get; set; } = new();

        [JsonPropertyName("safety_flags")]
        public List<string> SafetyFlags { get; set; } = new();

        [JsonPropertyName("sources")]
        public List<string> Sources { get; set; } = new();

        [JsonPropertyName("requires_urgent_care")]
        public bool RequiresUrgentCare { get; set; }
    }

    private sealed class PythonCandidate
    {
        [JsonPropertyName("disease")]
        public string Disease { get; set; } = string.Empty;

        [JsonPropertyName("confidence_score")]
        public double ConfidenceScore { get; set; }

        [JsonPropertyName("recommended_specialty")]
        public string RecommendedSpecialty { get; set; } = string.Empty;
    }

    private sealed class PythonSymptom
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("match_type")]
        public string MatchType { get; set; } = string.Empty;

        [JsonPropertyName("negated")]
        public bool Negated { get; set; }
    }
}
