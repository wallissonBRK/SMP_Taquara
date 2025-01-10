using Presentation.Models.Dto;
using System.Reflection.PortableExecutable;

namespace Presentation.Services.FinalInspect;

public class FinalInspectRequestService : IFinalInspectRequestService
{
    private readonly HttpClient _httpClient;
    private const string ApiOPEndpoint = "http://192.168.25.217:8085/v1/FinalInspect";

    public FinalInspectRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<RequestResponse> FinalInspectProduct(FinalInspectModel product) =>
        await GenericEndpointService.GenericPutEndpointObject(product, ApiOPEndpoint, _httpClient);
}
