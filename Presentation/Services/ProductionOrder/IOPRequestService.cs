using Presentation.Models;

namespace Presentation.Services.ProductionOrder;

public interface IOPRequestService
{
    Task<bool> CreateOPEPM(string NroOP);
    Task<bool> CreateOPCore(string NroOP);
    Task<bool> CreateOPTrafo(string NroOP);
    Task<bool> CreateOPProduct(string NroOP);
    Task<bool> CreateOPOrder(OrderModel OPModel);
    Task<bool> ExistsOP(OPModel op);
    Task<bool> ExistsProduct(OPModel op);
    Task<bool> CreateLot(LotModel lot);

}
