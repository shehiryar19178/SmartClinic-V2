namespace SmartClinic.Web.Services;

public class LanguageService
{
    public bool IsUrdu { get; private set; }
    public string Code => IsUrdu ? "ur" : "en";
    public event Action? OnChange;

    public void SetLanguage(string code)
    {
        var next = string.Equals(code, "ur", StringComparison.OrdinalIgnoreCase);
        if (IsUrdu == next) return;
        IsUrdu = next;
        OnChange?.Invoke();
    }

    public void Toggle()
    {
        IsUrdu = !IsUrdu;
        OnChange?.Invoke();
    }

    public string T(string key) => (IsUrdu ? Ur : En).TryGetValue(key, out var val) ? val : (En.TryGetValue(key, out var fallback) ? fallback : key);

    private static readonly Dictionary<string, string> En = new()
    {
        ["nav_home"] = "Home",
        ["nav_doctors"] = "Find Doctors",
        ["nav_triage"] = "AI Triage",
        ["nav_pricing"] = "Pricing",
        ["nav_help"] = "Help",
        ["nav_reports"] = "My Reports",
        ["nav_doctor_portal"] = "Doctor Portal",
        ["nav_admin"] = "Admin Panel",
        ["nav_signin"] = "Sign In",
        ["nav_get_started"] = "Get Started",
        ["nav_logout"] = "Logout",

        ["hero_badge"] = "✨ AI-Powered Triage · Admin-Verified Specialists",
        ["hero_title_1"] = "Smarter Healthcare Starts With",
        ["hero_title_2"] = "Trusted Guidance",
        ["hero_sub"] = "Describe your symptoms, receive structured AI precautions and urgency alerts, and book appointments exclusively with PMDC/Admin-verified specialists.",
        ["cta_triage"] = "Start AI Triage →",
        ["cta_free_account"] = "Create Free Account →",
        ["cta_doctors"] = "Browse Verified Doctors",
        ["how_kicker"] = "How It Works",
        ["how_title"] = "From Symptoms to Verified Care in 3 Steps",
        ["how_sub"] = "Built for safety, privacy, and clarity—so patients and doctors work together with confidence.",
        ["featured_kicker"] = "Trusted Directory",
        ["featured_title"] = "Featured Verified Specialists",
        ["view_all_doctors"] = "View All Doctors →",
        ["doc_banner_title"] = "Are You a Licensed Physician?",
        ["doc_banner_sub"] = "Submit your medical license and degree credentials. Once our Admin verifies your profile, you will go live to patients worldwide with AI pre-screened consultation summaries.",
        ["apply_doctor"] = "Apply as Doctor →",

        ["triage_title"] = "AI Clinical Triage & Referral",
        ["triage_sub"] = "Describe your symptoms clearly. Your assessment is securely saved to your personal health history.",
        ["triage_feeling"] = "How are you feeling today?",
        ["triage_feeling_sub"] = "Include duration, severity, and any related symptoms:",
        ["triage_analyze"] = "Analyze Symptoms",
        ["triage_analyzing"] = "Analyzing...",
        ["triage_reset"] = "Reset",
        ["triage_login_title"] = "Sign In Required",
        ["triage_login_sub"] = "For your privacy and clinical safety, AI Symptom Triage and specialist bookings require a secure logged-in account.",
        ["triage_emergency"] = "Emergency Red-Flag Alert",
        ["triage_possible"] = "Possible Conditions",
        ["triage_precautions"] = "Suggested Precautions",
        ["triage_referred"] = "Referred Specialist",

        ["login_title"] = "Sign In to Your Account",
        ["login_sub"] = "Enter your credentials to access your dashboard.",
        ["login_btn"] = "Sign In Securely →",
        ["register_title"] = "Create Your Account",
        ["pricing_title"] = "Simple, Transparent Pricing",
        ["help_title"] = "Frequently Asked Questions"
    };

    private static readonly Dictionary<string, string> Ur = new()
    {
        ["nav_home"] = "ہوم",
        ["nav_doctors"] = "تصدیق شدہ ڈاکٹرز",
        ["nav_triage"] = "AI تشخیص",
        ["nav_pricing"] = "پیکجز",
        ["nav_help"] = "مدد",
        ["nav_reports"] = "میری رپورٹس",
        ["nav_doctor_portal"] = "ڈاکٹر پورٹل",
        ["nav_admin"] = "ایڈمن پینل",
        ["nav_signin"] = "لاگ ان",
        ["nav_get_started"] = "اکاؤنٹ بنائیں",
        ["nav_logout"] = "لاگ آؤٹ",

        ["hero_badge"] = "✨ AI ٹریاج · ایڈمن سے تصدیق شدہ ماہر ڈاکٹرز",
        ["hero_title_1"] = "بہتر صحت کا آغاز",
        ["hero_title_2"] = "معتبر رہنمائی سے",
        ["hero_sub"] = "اپنی علامات بتائیں، فوری AI احتیاطی تدابیر اور ہنگامی انتباہ حاصل کریں، اور صرف PMDC اور ایڈمن سے تصدیق شدہ ماہر ڈاکٹرز سے اپوائنٹمنٹ بک کریں۔",
        ["cta_triage"] = "← AI تشخیص شروع کریں",
        ["cta_free_account"] = "← مفت اکاؤنٹ بنائیں",
        ["cta_doctors"] = "تصدیق شدہ ڈاکٹرز دیکھیں",
        ["how_kicker"] = "یہ کیسے کام کرتا ہے",
        ["how_title"] = "علامات سے مستند علاج تک صرف 3 مراحل",
        ["how_sub"] = "حفاظت، پرائیویسی اور اعتماد کے لیے تیار کردہ جدید ہیلتھ کیئر پلیٹ فارم۔",
        ["featured_kicker"] = "معتبر ڈائریکٹری",
        ["featured_title"] = "نمایاں تصدیق شدہ ماہرین",
        ["view_all_doctors"] = "← تمام ڈاکٹرز دیکھیں",
        ["doc_banner_title"] = "کیا آپ ایک مستند ڈاکٹر ہیں؟",
        ["doc_banner_sub"] = "اپنا میڈیکل لائسنس اور ڈگری دستاویزات جمع کروائیں۔ ایڈمن کی تصدیق کے بعد آپ کی پروفائل مریضوں کے لیے لائیو ہو جائے گی۔",
        ["apply_doctor"] = "← بطور ڈاکٹر اپلائی کریں",

        ["triage_title"] = "AI کلینیکل ٹریاج اور ریفرل",
        ["triage_sub"] = "اپنی علامات واضح طور پر لکھیں۔ آپ کی رپورٹ محفوظ طریقے سے آپ کے اکاؤنٹ میں محفوظ ہوگی۔",
        ["triage_feeling"] = "آج آپ کی طبیعت کیسی ہے؟",
        ["triage_feeling_sub"] = "علامات کی مدت، شدت اور دیگر تفصیلات شامل کریں:",
        ["triage_analyze"] = "علامات کا تجزیہ کریں",
        ["triage_analyzing"] = "تجزیہ جاری ہے...",
        ["triage_reset"] = "ری سیٹ",
        ["triage_login_title"] = "لاگ ان ضروری ہے",
        ["triage_login_sub"] = "آپ کی پرائیویسی اور حفاظت کے لیے AI تشخیص اور بکنگ صرف لاگ ان صارفین کے لیے ہے۔",
        ["triage_emergency"] = "ہنگامی طبی انتباہ",
        ["triage_possible"] = "ممکنہ وجوہات",
        ["triage_precautions"] = "تجویز کردہ احتیاطی تدابیر",
        ["triage_referred"] = "تجویز کردہ ماہر ڈاکٹر",

        ["login_title"] = "اپنے اکاؤنٹ میں لاگ ان کریں",
        ["login_sub"] = "ڈیش بورڈ تک رسائی کے لیے اپنی ای میل اور پاس ورڈ درج کریں۔",
        ["login_btn"] = "← محفوظ لاگ ان",
        ["register_title"] = "نیا اکاؤنٹ بنائیں",
        ["pricing_title"] = "سادہ اور شفاف پیکجز",
        ["help_title"] = "اکثر پوچھے گئے سوالات"
    };
}
