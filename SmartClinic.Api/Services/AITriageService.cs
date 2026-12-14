using System.Text;
using System.Text.Json;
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

    public AITriageService(HttpClient httpClient, IConfiguration config, ILogger<AITriageService> logger)
    {
        _httpClient = httpClient;
        _config = config;
        _logger = logger;
    }

    public async Task<GeminiTriageResponseDto> AnalyzeSymptomsAsync(string symptoms, List<string> validSpecializations)
    {
        var pythonApiUrl = _config["AI:PythonRagEndpoint"] ?? "http://localhost:8000/predict";

        try
        {
            var payload = new
            {
                symptoms = symptoms,
                allowed_specializations = validSpecializations
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(pythonApiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<GeminiTriageResponseDto>(json, options);

                if (result != null)
                {
                    if (!validSpecializations.Contains(result.RecommendedSpecialization, StringComparer.OrdinalIgnoreCase))
                    {
                        result.RecommendedSpecialization = "General Physician";
                    }
                    return result;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"External RAG Server unreachable at {pythonApiUrl}. Using local bilingual fallback. Details: {ex.Message}");
        }

        return RunOfflineFallback(symptoms);
    }

    private GeminiTriageResponseDto RunOfflineFallback(string symptoms)
    {
        var lower = symptoms.ToLower();

        if (lower.Contains("chest") || lower.Contains("heart") || lower.Contains("shortness of breath") || lower.Contains("سینے") || lower.Contains("دل") || lower.Contains("سانس"))
        {
            return new GeminiTriageResponseDto
            {
                PossibleConditions = new List<string> { "Angina", "Acute Cardiac Event", "Severe Anxiety" },
                PossibleConditionsUrdu = new List<string> { "انجائنا (دل کے درد کی علامت)", "دل کا ہنگامی عارضہ", "شدید گھبراہٹ" },
                UrgencyLevel = "Emergency",
                RecommendedSpecialization = "Cardiologist",
                GeneralRemedies = new List<string> { "Stop all physical activity immediately", "Sit upright and stay calm", "Seek emergency medical care right away" },
                GeneralRemediesUrdu = new List<string> { "فوری طور پر تمام جسمانی سرگرمیاں روک دیں", "سیدھے بیٹھ جائیں اور پرسکون رہیں", "فوری طور پر قریبی ایمرجنسی اسپتال جائیں" }
            };
        }

        if (lower.Contains("throat") || lower.Contains("ear") || lower.Contains("sinus") || lower.Contains("گلے") || lower.Contains("کان") || lower.Contains("نزلہ"))
        {
            return new GeminiTriageResponseDto
            {
                PossibleConditions = new List<string> { "Acute Pharyngitis", "Tonsillitis", "Sinusitis" },
                PossibleConditionsUrdu = new List<string> { "گلے کی شدید سوزش", "ٹانسلز (گلے کے غدود کی سوجن)", "سائنس انفیکشن" },
                UrgencyLevel = "Moderate",
                RecommendedSpecialization = "ENT Specialist",
                GeneralRemedies = new List<string> { "Gargle with warm salt water", "Stay hydrated with warm fluids", "Rest your voice" },
                GeneralRemediesUrdu = new List<string> { "نیم گرم نمک والے پانی سے غرارے کریں", "گرم مشروبات اور پانی کا زیادہ استعمال کریں", "آواز کو آرام دیں" }
            };
        }

        if (lower.Contains("rash") || lower.Contains("skin") || lower.Contains("itch") || lower.Contains("خارش") || lower.Contains("جلد") || lower.Contains("دانے"))
        {
            return new GeminiTriageResponseDto
            {
                PossibleConditions = new List<string> { "Contact Dermatitis", "Allergic Reaction", "Eczema" },
                PossibleConditionsUrdu = new List<string> { "جلد کی الرجی (ڈرمٹائٹس)", "الرجک ری ایکشن", "ایگزیما" },
                UrgencyLevel = "Low",
                RecommendedSpecialization = "Dermatologist",
                GeneralRemedies = new List<string> { "Apply a cool compress", "Avoid scratching or harsh soaps", "Use fragrance-free moisturizer" },
                GeneralRemediesUrdu = new List<string> { "متاثرہ جگہ پر ٹھنڈی پٹی رکھیں", "کھجانے اور تیز صابن کے استعمال سے گریز کریں", "خوشبو کے بغیر موئسچرائزر استعمال کریں" }
            };
        }

        if (lower.Contains("headache") || lower.Contains("migraine") || lower.Contains("dizzy") || lower.Contains("سر") || lower.Contains("چکر"))
        {
            return new GeminiTriageResponseDto
            {
                PossibleConditions = new List<string> { "Migraine", "Tension Headache", "Vertigo" },
                PossibleConditionsUrdu = new List<string> { "آدھے سر کا درد (مائیگرین)", "تناؤ کا سر درد", "چکر آنا" },
                UrgencyLevel = "Moderate",
                RecommendedSpecialization = "Neurologist",
                GeneralRemedies = new List<string> { "Rest in a dark, quiet room", "Stay hydrated", "Avoid screen glare" },
                GeneralRemediesUrdu = new List<string> { "اندھیرے اور پرسکون کمرے میں آرام کریں", "پانی وافر مقدار میں پئیں", "موبائل اور کمپیوٹر اسکرین سے گریز کریں" }
            };
        }

        return new GeminiTriageResponseDto
        {
            PossibleConditions = new List<string> { "Viral Upper Respiratory Infection", "Seasonal Flu" },
            PossibleConditionsUrdu = new List<string> { "وائرل انفیکشن", "موسمی نزلہ و بخار" },
            UrgencyLevel = "Low",
            RecommendedSpecialization = "General Physician",
            GeneralRemedies = new List<string> { "Get plenty of rest", "Drink fluids regularly", "Monitor body temperature" },
            GeneralRemediesUrdu = new List<string> { "مکمل آرام کریں", "باقاعدگی سے پانی اور جوس پئیں", "بخار باقاعدگی سے چیک کرتے رہیں" }
        };
    }
}
