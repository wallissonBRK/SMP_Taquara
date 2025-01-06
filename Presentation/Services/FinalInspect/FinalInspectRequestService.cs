using Presentation.Models.Dto;
using System.Reflection.PortableExecutable;

namespace Presentation.Services.FinalInspect;

public class FinalInspectRequestService : IFinalInspectRequestService
{
    private readonly HttpClient _httpClient;
    private const string ApiOPEndpoint = "https://localhost:7094/v1/FinalInspect";

    public FinalInspectRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<RequestResponse> FinalInspectProduct(FinalInspectModel product) =>
        await GenericEndpointService.GenericPutEndpointObject(product, ApiOPEndpoint, _httpClient);
}
