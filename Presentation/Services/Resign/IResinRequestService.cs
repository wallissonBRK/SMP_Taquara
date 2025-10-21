using Presentation.Models.Dto;

namespace Presentation.Services.Resign;

public interface IResinRequestService
{
    Task<RequestResponse> ResinProduct(ResinModel resin);
}
