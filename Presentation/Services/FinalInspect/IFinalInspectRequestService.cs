using Presentation.Models.Dto;

namespace Presentation.Services.FinalInspect;

public interface IFinalInspectRequestService
{
    Task<RequestResponse<FinalInspectModel>> FinalInspectProduct(FinalInspectModel product);
}
