using Presentation.Models.Dto;

namespace Presentation.Services.FinalInspect;

public class FinalInspectRequestService : IFinalInspectRequestService
{
    private readonly HttpClient _httpClient;
    private const string ApiOPEndpoint = "http://192.168.25.217:8085/v1/FinalInspect";

    public FinalInspectRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<RequestResponse<FinalInspectModel>> FinalInspectProduct(FinalInspectModel product) =>
        await GenericEndpointService.GenericPutEndpointAsync<FinalInspectModel>(product, ApiOPEndpoint, _httpClient);
}
