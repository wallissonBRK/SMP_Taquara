using Presentation.Components.Models;

namespace Presentation.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginDto login);
    void LogoutAsync();
    Task<bool> IsAuthenticatedAsync();
    Task<string?> GetTokenAsync();
}
