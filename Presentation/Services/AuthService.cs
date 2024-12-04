using Blazorise.Extensions;
using Newtonsoft.Json;
using Presentation.Components.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Presentation.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _http;

    public AuthService(HttpClient http)
    {
        _http = http;
    }

    public Task<bool> IsAuthenticatedAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<LoginResponse> LoginAsync(LoginDto login)
    {
        var response = await _http.PostAsJsonAsync("http://localhost:5043/v1/login", login);

        if (!response.IsSuccessStatusCode)
        {
            return new LoginResponse
            {
                Success = false,
                Message = "Falha no login. Verifique suas credenciais."
            };
        }

        var content = await response.Content.ReadAsStringAsync();
        var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(content);

        if (!string.IsNullOrEmpty(loginResponse!.Token))
            await SecureStorage.Default.SetAsync("jwt_token", loginResponse.Token);
        
        else
            return new LoginResponse { Success = false, Message = "Falha no login. Verifique suas credenciais." };
        

        return new LoginResponse { Success = true, Token = loginResponse.Token };
    }

    public async Task<string?> GetTokenAsync()
    {
        return await SecureStorage.Default.GetAsync("jwt_token");
    }

    public void LogoutAsync()
    {
        SecureStorage.Default.Remove("jwt_token");
    }
}
