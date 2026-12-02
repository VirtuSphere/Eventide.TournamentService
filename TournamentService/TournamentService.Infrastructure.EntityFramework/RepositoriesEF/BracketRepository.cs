using TournamentService.Domain;
using TournamentService.Domain.Repositories.Abstractions.Repositories;

namespace TournamentService.Infrastructure.EntityFramework.RepositoriesEF;

public sealed class BracketRepository(ApplicationDbContext context)
    : EfRepository<Bracket, Guid>(context), IBracketRepository
{
}
