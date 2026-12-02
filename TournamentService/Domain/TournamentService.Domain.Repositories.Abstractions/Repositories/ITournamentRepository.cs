using TournamentService.Domain.Base;
using TournamentService.Domain.Repositories.Abstractions.Base;

namespace TournamentService.Domain.Repositories.Abstractions.Repositories;

public interface ITournamentRepository : IRepository<Tournament, Guid>
{
}
