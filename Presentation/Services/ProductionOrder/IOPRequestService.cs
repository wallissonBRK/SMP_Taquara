using Presentation.Models.Dto;

namespace Presentation.Services.ProductionOrder;

public interface IOPRequestService
{
    Task<List<T>> CreateOP<T>(string NroOP, string endpointSuffix) where T : class;
    List<T> ConvertToTypedList<T>(List<object> inputList) where T : class;
    Task<RequestResponse> CreateOPOrder(OrderModel OPModel);
    Task<RequestResponse> ExistsOP(OPModel op);
    Task<RequestResponse> ExistsProduct(OPModel op);
    Task<RequestResponse> CreateLot(LotModel lot);
    Task<RequestResponse> AddProductLot(ProductLot product);
}
