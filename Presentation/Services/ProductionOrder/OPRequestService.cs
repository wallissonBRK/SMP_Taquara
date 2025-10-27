using Newtonsoft.Json;
using Presentation.Models.Dto;
using System.Net.Http.Headers;
using System.Text;

namespace Presentation.Services.ProductionOrder;

public class OPRequestService : IOPRequestService
{
    private readonly HttpClient _httpClient;
    private const string ApiOPEndpoint = "https://localhost:5082/v1/";

    public OPRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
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

    public async Task<RequestResponse<LotModel>> CreateLot(LotModel lot) =>
        await GenericEndpointService.GenericEndpointAsync<LotModel>(lot, ApiOPEndpoint + "lot/Create", _httpClient);

    public async Task<RequestResponse<ProductLot>> AddProductLot(ProductLot product) =>
        await GenericEndpointService.GenericPutEndpointAsync<ProductLot>(product, ApiOPEndpoint + "lot/Add", _httpClient);

    public async Task<RequestResponse<OrderModel>> ExistsOP(OPModel op) =>
        await GenericEndpointService.GenericEndpointAsync<OrderModel>(op, ApiOPEndpoint + "op/exists/", _httpClient);

    public async Task<RequestResponse<OPModel>> ExistsProduct(OPModel op) =>
        await GenericEndpointService.GenericEndpointAsync<OPModel>(op, ApiOPEndpoint + "product/exists/", _httpClient);

    public async Task<RequestResponse<OPModel>> CreateOPOrder(OrderModel OPModel) =>
        await GenericEndpointService.GenericEndpointAsync<OPModel>(OPModel, ApiOPEndpoint + "op/Create", _httpClient);

    private static async Task<List<object>> GenericOPEndpoint(string NroOP, string UrlEndpoint)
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
