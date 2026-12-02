using TournamentService.Application.Models.Tournament;
using TournamentService.Application.Services.Abstractions.Base;

namespace TournamentService.Application.Services.Abstractions;

public interface ITournamentApplicationService : IApplicationService<TournamentModel, CreateTournamentModel, Guid>
{
    Task<bool> RegisterTeamAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> UnregisterTeamAsync(Guid id, CancellationToken cancellationToken = default);
}
