using Presentation.Models.Dto;

namespace Presentation.Services.Matching;

public interface IMatchingRequestService
{
    Task<RequestResponse<MatchingModel>> MatchingModule(MatchingModel matching);
}
