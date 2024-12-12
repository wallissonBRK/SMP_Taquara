using Presentation.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Presentation.Services.ProductionOrder;

public class OPRequestService : IOPRequestService
{
    private readonly HttpClient _httpClient;
    private const string ApiOPEndpoint = "http://localhost:5082/v1/";

    public OPRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> CreateOPCore(string NroOP) =>
        await GenericEndpoint(NroOP, "core/Create");

    public async Task<bool> CreateOPEPM(string NroOP) =>
        await GenericEndpoint(NroOP, "epm/Create");

    public async Task<bool> CreateOPTrafo(string NroOP) =>
        await GenericEndpoint(NroOP, "trafo/Create");

    public async Task<bool> CreateOPProduct(string NroOP) =>
        await GenericEndpoint(NroOP, "product/Create");

    public async Task<bool> ExistsOP(OPModel op) =>
        await GenericEndpointObject(op, "op/exists/", _httpClient);

    public async Task<bool> ExistsProduct(OPModel op) =>
        await GenericEndpointObject(op, "product/exists/", _httpClient);

    public async Task<bool> CreateOPOrder(OrderModel OPModel) =>
        await GenericEndpointObject(OPModel, "op/Create", _httpClient);

    private static async Task<bool> GenericEndpoint(string NroOP, string UrlEndpoint)
    {
        // Recupera o token JWT do armazenamento seguro
        var token = await SecureStorage.Default.GetAsync("jwt_token");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("Token JWT não encontrado.");
            return false;
        }

        // Configura o conteúdo da requisição
        var requestData = new { NroOP };
        var jsonContent = new StringContent(
            JsonSerializer.Serialize(requestData),
            Encoding.UTF8,
            "application/json"
        );

        try
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    (message, cert, chain, errors) => true
            };

            var _httpClient = new HttpClient(handler);
            // Configura o cabeçalho de autorização com o token
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // Envia a requisição POST
            var response = await _httpClient.PostAsync(ApiOPEndpoint + UrlEndpoint, jsonContent);

            // Retorna true se a resposta for sucesso (status 2xx)
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Requisição bem-sucedida.");
                return true;
            }

            Console.WriteLine($"Erro na requisição: {response.StatusCode}");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erro ao enviar a requisição: {ex.Message}");
        }

        return false;
    }
    private static async Task<bool> GenericEndpointObject(Object obj, string UrlEndpoint, HttpClient httpClient)
    {
        // Recupera o token JWT do armazenamento seguro
        var token = await SecureStorage.Default.GetAsync("jwt_token");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("Token JWT não encontrado.");
            return false;
        }

        // Configura o conteúdo da requisição
        var requestData = new { obj };

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var jsonContent = new StringContent(
            JsonSerializer.Serialize(obj, options),
            Encoding.UTF8,
            "application/json"
        );

        try
        {
            // Configura o cabeçalho de autorização com o token
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // Envia a requisição POST
            var response = await httpClient.PostAsync(ApiOPEndpoint + UrlEndpoint, jsonContent);

            // Retorna true se a resposta for sucesso (status 2xx)
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Requisição bem-sucedida.");
                return true;
            }

            Console.WriteLine($"Erro na requisição: {response.StatusCode}");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erro ao enviar a requisição: {ex.Message}");
        }

        return false;
    }
}
