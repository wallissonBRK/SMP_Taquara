using Presentation.Models.Dto;
using System.Net.Http;
using System.Threading.Tasks;

namespace Presentation.Services.Status
{
    public class StatusRequestService : IStatusRequestService
    {
        private readonly HttpClient _httpClient;
        private const string ApiEndpoint = "http://localhost:5284/v1/product-status";

        public StatusRequestService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<RequestResponse> StatusProduct(StatusProductModel product)
        {
            var url = $"{ApiEndpoint}?nroSerie={product.SerialNumber}";
            return await GenericEndpointService.GenericGetEndpoint(url, _httpClient);
        }
    }
}
