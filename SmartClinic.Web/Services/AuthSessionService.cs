using System.Net.Http.Headers;
using SmartClinic.Shared.DTOs;

namespace SmartClinic.Web.Services;

public class AuthSessionService
{
    public AuthResponseDto? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser != null && !string.IsNullOrEmpty(CurrentUser.Token);
    public bool IsAdmin => IsAuthenticated && CurrentUser!.Role == "Admin";
    public bool IsDoctor => IsAuthenticated && CurrentUser!.Role == "Doctor";
    public bool IsApprovedDoctor => IsDoctor && string.Equals(CurrentUser!.VerificationStatus, "Approved", StringComparison.OrdinalIgnoreCase);
    public bool IsPatient => IsAuthenticated && CurrentUser!.Role == "Patient";

    public event Action? OnChange;

    public void SetUser(AuthResponseDto user)
    {
        CurrentUser = user;
        OnChange?.Invoke();
    }

    public void UpdatePlan(string planName)
    {
        if (CurrentUser != null)
        {
            CurrentUser.SubscriptionPlan = planName;
            OnChange?.Invoke();
        }
    }

    public void AttachToken(HttpClient http)
    {
        if (IsAuthenticated && !string.IsNullOrEmpty(CurrentUser?.Token))
        {
            http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", CurrentUser.Token);
        }
        else
        {
            http.DefaultRequestHeaders.Authorization = null;
        }
    }

    public void Logout()
    {
        CurrentUser = null;
        OnChange?.Invoke();
    }
}
