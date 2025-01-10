using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Presentation.Models.Dto;
using Presentation.Services;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Presentation.Services.ProductionOrder;

public class OPRequestService : IOPRequestService
{
    private readonly HttpClient _httpClient;
    private string ApiOPEndpoint = string.Empty;

    public OPRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;

        var apiEndpointConfig = new ApiEndpointConfig();

        ApiOPEndpoint = apiEndpointConfig.UrlOrdemProducao;
    }

    public async Task<List<T>> CreateOP<T>(string NroOP, string endpointSuffix) where T : class
    {
        var response = await GenericOPEndpoint(NroOP, endpointSuffix);

        if (!string.IsNullOrWhiteSpace(response.ToString()))
            return ConvertToTypedList<T>(response);

        return new List<T>();
    }

    public List<T> ConvertToTypedList<T>(List<object> inputList) where T : class
    {
        // Inicializa a lista genérica
        var result = new List<T>();

        foreach (var item in inputList)
        {
            try
            {
                // Converte o objeto para string JSON
                string json = JsonConvert.SerializeObject(item);

                // Desserializa o JSON para um objeto do tipo T
                var typedObject = JsonConvert.DeserializeObject<T>(json);

                if (typedObject != null)
                {
                    result.Add(typedObject);
                }
            }
            catch (System.Text.Json.JsonException ex)
            {
                Console.WriteLine($"Erro ao desserializar o objeto: {ex.Message}");
            }
        }

        return result;
    }

    public async Task<RequestResponse> CreateLot(LotModel lot) =>
        await GenericEndpointService.GenericEndpointObject(lot, ApiOPEndpoint + "lot/Create", _httpClient);

    public async Task<RequestResponse> AddProductLot(ProductLot product) =>
        await GenericEndpointService.GenericPutEndpointObject(product, ApiOPEndpoint + "lot/Add", _httpClient);

    public async Task<RequestResponse> ExistsOP(OPModel op) =>
        await GenericEndpointService.GenericEndpointObject(op, ApiOPEndpoint + "op/exists/", _httpClient);

    public async Task<RequestResponse> ExistsProduct(OPModel op) =>
        await GenericEndpointService.GenericEndpointObject(op, ApiOPEndpoint + "product/exists/", _httpClient);

    public async Task<RequestResponse> CreateOPOrder(OrderModel OPModel) =>
        await GenericEndpointService.GenericEndpointObject(OPModel, ApiOPEndpoint + "op/Create", _httpClient);

    private async Task<List<object>> GenericOPEndpoint(string NroOP, string UrlEndpoint)
    {
        // Recupera o token JWT do armazenamento seguro
        var token = await SecureStorage.Default.GetAsync("jwt_token");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("Token JWT não encontrado.");
            return new List<object>();
        }

        // Configura o conteúdo da requisição
        var requestData = new { NroOP };
        var jsonContent = new StringContent(
            System.Text.Json.JsonSerializer.Serialize(requestData),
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
                var jsonString = await response.Content.ReadAsStringAsync();

                // Supondo que a resposta seja uma lista de objetos Product
                var produtos = JsonConvert.DeserializeObject<List<object>>(jsonString);
                return produtos!;
            }

            Console.WriteLine($"Erro na requisição: {response.StatusCode}");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erro ao enviar a requisição: {ex.Message}");
        }

        return new List<object>();
    }
}
