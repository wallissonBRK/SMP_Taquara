using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Presentation.Models.Dto;

namespace Presentation.Services.Matching;

public class MatchingRequestService : IMatchingRequestService
{
    private readonly HttpClient _httpClient;
    private string ApiOPEndpoint = string.Empty;

    public MatchingRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;

        var apiEndpointConfig = new ApiEndpointConfig();

        ApiOPEndpoint = apiEndpointConfig.UrlCasModulos;
    }

    public async Task<RequestResponse> MatchingModule(MatchingModel matching) =>
        await GenericEndpointService.GenericMatchingEndpoint(matching, ApiOPEndpoint, _httpClient, matching.NroSerie);
}
