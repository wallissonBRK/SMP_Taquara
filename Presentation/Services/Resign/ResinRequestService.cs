using Presentation.Models;

namespace Presentation.Services.Resign;

public class ResinRequestService : IResinRequestService
{
    private readonly HttpClient _httpClient;
    private const string ApiOPEndpoint = "https://localhost:7210/v1/Product";

    public ResinRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> ResinProduct(ResinModel resin) =>
        await GenericEndpointService.GenericPutEndpointObject(resin, ApiOPEndpoint, _httpClient);
}
