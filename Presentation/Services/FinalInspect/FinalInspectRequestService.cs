using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Presentation.Models.Dto;

namespace Presentation.Services.FinalInspect;

public class FinalInspectRequestService : IFinalInspectRequestService
{
    private readonly HttpClient _httpClient;
    private string ApiFinalInspectEndpoint = string.Empty;

    public FinalInspectRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;

        var apiEndpointConfig = new ApiEndpointConfig();

        ApiFinalInspectEndpoint = apiEndpointConfig.UrlInspecaoFinal;
    }

    public async Task<RequestResponse> FinalInspectProduct(FinalInspectModel product) =>
        await GenericEndpointService.GenericPutEndpointObject(product, ApiFinalInspectEndpoint, _httpClient);
}
