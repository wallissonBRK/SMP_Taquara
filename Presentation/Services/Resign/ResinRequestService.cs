using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Presentation.Models.Dto;

namespace Presentation.Services.Resign;

public class ResinRequestService : IResinRequestService
{
    private readonly HttpClient _httpClient;
    private string ApiResinagemEndpoint = string.Empty;

    public ResinRequestService(HttpClient httpClient, string ApiResinagemEndpoint)
    {
        _httpClient = httpClient;

        var apiEndpointConfig = new ApiEndpointConfig();

        ApiResinagemEndpoint = apiEndpointConfig.UrlResinagem;
    }

    public async Task<RequestResponse> ResinProduct(ResinModel resin) =>
        await GenericEndpointService.GenericPutEndpointObject(resin, ApiResinagemEndpoint, _httpClient);
}
