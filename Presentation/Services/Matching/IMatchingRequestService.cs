using Presentation.Models;

namespace Presentation.Services.Matching;

public interface IMatchingRequestService
{
    Task<bool> MatchingModule(MatchingModel matching);
}
