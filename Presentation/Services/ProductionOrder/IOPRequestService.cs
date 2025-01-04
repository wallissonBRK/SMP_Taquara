using Presentation.Models;

namespace Presentation.Services.ProductionOrder;

public interface IOPRequestService
{
    Task<List<T>> CreateOP<T>(string NroOP, string endpointSuffix) where T : class;
    List<T> ConvertToTypedList<T>(List<object> inputList) where T : class;
    Task<bool> CreateOPOrder(OrderModel OPModel);
    Task<bool> ExistsOP(OPModel op);
    Task<bool> ExistsProduct(OPModel op);
    Task<bool> CreateLot(LotModel lot);
    Task<bool> AddProductLot(ProductLot product);
}
