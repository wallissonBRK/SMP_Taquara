using Presentation.Models.Dto;

namespace Presentation.Services.Matching;

public class MatchingRequestService : IMatchingRequestService
{
    private readonly HttpClient _httpClient;
    private const string ApiOPEndpoint = "https://localhost:7136/v1/";

    public MatchingRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<RequestResponse<MatchingModel>> MatchingModule(MatchingModel matching) =>
        await GenericEndpointService.GenericMatchingEndpointAsync<MatchingModel>(matching, ApiOPEndpoint, _httpClient, matching.NroSerie);
}
