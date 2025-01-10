using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Presentation.Models.Dto;
using System.Net.Http.Json;
using System.Text.Json;

namespace Presentation.Services.Authentication;

public class AuthService : IAuthService
{
    private string ApiLoginEndpoint = string.Empty;

    private readonly HttpClient _httpClient;
    private const string TokenKey = "jwt_token";

    private TaskCompletionSource<bool> _authStateChanged = new TaskCompletionSource<bool>();

    public event Func<Task> AuthenticationStateChanged;

    public void NotifyAuthenticationStateChanged()
    {
        AuthenticationStateChanged?.Invoke();
        _authStateChanged.TrySetResult(true);
        _authStateChanged = new TaskCompletionSource<bool>();
    }

    public async Task<bool> WaitForAuthenticationStateChangedAsync()
    {
        return await _authStateChanged.Task;
    }

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        
        var apiEndpointConfig = new ApiEndpointConfig();

        ApiLoginEndpoint = apiEndpointConfig.UrlUsuario;
    }

    public async Task<LoginResponse> LoginAsync(LoginDto login)
    {
        var loginResponseDto = new LoginResponse();
        try
        {
            var response = await _httpClient.PostAsJsonAsync(ApiLoginEndpoint + "/v1/login", login);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent);

                if (loginResponse?.Token != null)
                {
                    await SecureStorage.Default.SetAsync(TokenKey, loginResponse.Token);
                    loginResponseDto.Success = true;
                    loginResponseDto.Token = loginResponse.Token;
                    return loginResponseDto;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro durante o login: {ex.Message}");
        }

        return loginResponseDto;
    }

    public async Task<string> GetTokenAsync()
    {
        return await SecureStorage.Default.GetAsync(TokenKey) ?? string.Empty;
    }

    public void LogoutAsync()
    {
        SecureStorage.Default.Remove(TokenKey);
    }

    public async Task<bool> ValidationToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        try
        {
            // Configura o cabeçalho de autenticação com o token
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Envia uma requisição GET para o endpoint de validação
            var response = await _httpClient.GetAsync(ApiLoginEndpoint + "/");

            // Retorna true se o status da resposta for 200 (OK)
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao validar o token: {ex.Message}");
            return false;
        }
    }
    public async Task<bool> IsUserAuthenticated()
    {
        var token = await GetTokenAsync();
        return await ValidationToken(token);
    }
}
