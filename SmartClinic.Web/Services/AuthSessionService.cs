using SmartClinic.Shared.DTOs;

namespace SmartClinic.Web.Services;

public class AuthSessionService
{
    public AuthResponseDto? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser != null && !string.IsNullOrEmpty(CurrentUser.Token);
    public bool IsDoctor => IsAuthenticated && (CurrentUser!.Role == "Doctor" || CurrentUser.Role == "Admin");
    public bool IsPatient => IsAuthenticated && CurrentUser!.Role == "Patient";

    public event Action? OnChange;

    public void SetUser(AuthResponseDto user)
    {
        CurrentUser = user;
        OnChange?.Invoke();
    }

    public void Logout()
    {
        CurrentUser = null;
        OnChange?.Invoke();
    }
}
