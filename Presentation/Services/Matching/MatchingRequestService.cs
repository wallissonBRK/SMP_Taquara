using Presentation.Models;

namespace Presentation.Services.Matching;

public class MatchingRequestService : IMatchingRequestService
{
    private readonly HttpClient _httpClient;
    private const string ApiOPEndpoint = "https://localhost:7210/v1/Product";

    public MatchingRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> MatchingModule(MatchingModel matching) =>
        await GenericEndpointService.GenericMatchingEndpoint(matching, ApiOPEndpoint, _httpClient, matching.NroSerie);
}
