using Presentation.Models;

namespace Presentation.Services.Resign;

public interface IResinRequestService
{
    Task<bool> ResinProduct(ResinModel resin);
}
