using TournamentService.Application.Models.Bracket;
using TournamentService.Application.Services.Abstractions.Base;

namespace TournamentService.Application.Services.Abstractions;

public interface IBracketApplicationService : IApplicationService<BracketModel, CreateBracketModel, Guid>
{
}
