using Presentation.Models.Dto;

namespace Presentation.Services.Resign;

public interface IResinRequestService
{
    Task<RequestResponse<ResinModel>> ResinProduct(ResinModel resin);
}
