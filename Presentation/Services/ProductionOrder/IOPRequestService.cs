using Presentation.Models.Dto;

namespace Presentation.Services.ProductionOrder;

public interface IOPRequestService
{
    Task<List<T>> CreateOP<T>(string NroOP, string endpointSuffix) where T : class;
    List<T> ConvertToTypedList<T>(List<object> inputList) where T : class;
    Task<RequestResponse<OPModel>> CreateOPOrder(OrderModel OPModel);
    Task<RequestResponse<OrderModel>> ExistsOP(OPModel op);
    Task<RequestResponse<OPModel>> ExistsProduct(OPModel op);
    Task<RequestResponse<LotModel>> CreateLot(LotModel lot);
    Task<RequestResponse<ProductLot>> AddProductLot(ProductLot product);
}
