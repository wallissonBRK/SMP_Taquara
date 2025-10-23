using Presentation.Models.Dto;

namespace Presentation.Services.FinalInspect;

public class FinalInspectRequestService : IFinalInspectRequestService
{
    private readonly HttpClient _httpClient;
    private const string ApiOPEndpoint = "https://localhost:7094/v1/FinalInspect";

    public FinalInspectRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<RequestResponse<FinalInspectModel>> FinalInspectProduct(FinalInspectModel product) =>
        await GenericEndpointService.GenericPutEndpointAsync<FinalInspectModel>(product, ApiOPEndpoint, _httpClient);
}
