using Presentation.Models.Dto;

namespace Presentation.Services.FinalInspect;

public interface IFinalInspectRequestService
{
    Task<RequestResponse> FinalInspectProduct(FinalInspectModel product);
}
