using Presentation.Models;

namespace Presentation.Services.FinalInspect;

public interface IFinalInspectRequestService
{
    Task<bool> FinalInspectProduct(FinalInspectModel product);
}
