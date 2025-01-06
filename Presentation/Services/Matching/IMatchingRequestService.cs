using Presentation.Models.Dto;

namespace Presentation.Services.Matching;

public interface IMatchingRequestService
{
    Task<RequestResponse> MatchingModule(MatchingModel matching);
}
