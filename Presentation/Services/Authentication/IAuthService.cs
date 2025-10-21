using Presentation.Models.Dto;

namespace Presentation.Services.Authentication;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginDto login);
    Task<string> GetTokenAsync();
    void LogoutAsync();
    Task<bool> ValidationToken(string token);
    Task<bool> IsUserAuthenticated();

    public event Func<Task> AuthenticationStateChanged;
    Task<bool> WaitForAuthenticationStateChangedAsync(int timeoutMs = 10000);
    void NotifyAuthenticationStateChanged();
}
