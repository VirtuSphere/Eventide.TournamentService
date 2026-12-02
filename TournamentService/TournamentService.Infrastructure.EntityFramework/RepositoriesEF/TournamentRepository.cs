using Microsoft.EntityFrameworkCore;
using TournamentService.Domain;
using TournamentService.Domain.Repositories.Abstractions.Repositories;

namespace TournamentService.Infrastructure.EntityFramework.RepositoriesEF;

public sealed class TournamentRepository(ApplicationDbContext context)
    : EfRepository<Tournament, Guid>(context), ITournamentRepository
{
    public override async Task<Tournament?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await context.Tournaments
            .Include(x => x.Organizer)
            .Include(x => x.Bracket)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public new async Task<IReadOnlyCollection<Tournament>> GetAllAsync(CancellationToken cancellationToken = default)
        => await context.Tournaments
            .Include(x => x.Organizer)
            .Include(x => x.Bracket)
            .ToListAsync(cancellationToken);
}
