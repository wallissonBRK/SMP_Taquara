using Presentation.Models;
using Presentation.Services;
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
        await GenericOPEndpoint(NroOP, "core/Create");

    public async Task<bool> CreateOPEPM(string NroOP) =>
        await GenericOPEndpoint(NroOP, "epm/Create");

    public async Task<bool> CreateOPTrafo(string NroOP) =>
        await GenericOPEndpoint(NroOP, "trafo/Create");

    public async Task<bool> CreateOPProduct(string NroOP) =>
        await GenericOPEndpoint(NroOP, "product/Create");

    public async Task<bool> CreateLot(LotModel lot) =>
        await GenericEndpointService.GenericEndpointObject(lot, ApiOPEndpoint + "lot/Create", _httpClient);

    public async Task<bool> ExistsOP(OPModel op) =>
        await GenericEndpointService.GenericEndpointObject(op, ApiOPEndpoint + "op/exists/", _httpClient);

    public async Task<bool> ExistsProduct(OPModel op) =>
        await GenericEndpointService.GenericEndpointObject(op, ApiOPEndpoint + "product/exists/", _httpClient);

    public async Task<bool> CreateOPOrder(OrderModel OPModel) =>
        await GenericEndpointService.GenericEndpointObject(OPModel, ApiOPEndpoint + "op/Create", _httpClient);

    private static async Task<bool> GenericOPEndpoint(string NroOP, string UrlEndpoint)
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
}
