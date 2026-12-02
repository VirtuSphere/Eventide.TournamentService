using AutoMapper;
using TournamentService.Application.Models.Tournament;
using TournamentService.Application.Services.Abstractions;
using TournamentService.Domain;
using TournamentService.Domain.Repositories.Abstractions.Repositories;
using TournamentService.ValueObjects;

namespace TournamentService.Application.Services;

public sealed class TournamentApplicationService(
    ITournamentRepository tournamentRepository,
    IOrganizerRepository organizerRepository,
    IBracketRepository bracketRepository,
    IMapper mapper) : ITournamentApplicationService
{
    public async Task<IEnumerable<TournamentModel>> GetModelsAsync(CancellationToken cancellationToken = default)
        => (await tournamentRepository.GetAllAsync(cancellationToken)).Select(mapper.Map<TournamentModel>);

    public async Task<TournamentModel?> GetModelByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tournament = await tournamentRepository.GetByIdAsync(id, cancellationToken);
        return tournament is null ? null : mapper.Map<TournamentModel>(tournament);
    }

    public async Task<TournamentModel?> CreateModelAsync(CreateTournamentModel information, CancellationToken cancellationToken = default)
    {
        var organizer = await organizerRepository.GetByIdAsync(information.OrganizerId, cancellationToken);
        var bracket = await bracketRepository.GetByIdAsync(information.BracketId, cancellationToken);
        if (organizer is null || bracket is null)
            return null;

        var tournament = organizer.CreateTournament(
            new TournamentName(information.TournamentName),
            new Game(information.Game),
            information.StartDate,
            information.EndDate,
            information.TournamentFormat,
            new MaxTeams(information.MaxTeams),
            new Money(information.PrizePool),
            bracket);

        tournament.OpenRegistration();
        await tournamentRepository.AddAsync(tournament, cancellationToken);
        return mapper.Map<TournamentModel>(tournament);
    }

    public async Task<bool> UpdateModelAsync(TournamentModel model, CancellationToken cancellationToken = default)
    {
        var tournament = await tournamentRepository.GetByIdAsync(model.Id, cancellationToken);
        var bracket = await bracketRepository.GetByIdAsync(model.BracketId, cancellationToken);
        if (tournament is null || bracket is null)
            return false;

        var updated = tournament.Update(
            new TournamentName(model.TournamentName),
            new Game(model.Game),
            model.StartDate,
            model.EndDate,
            model.Status,
            model.TournamentFormat,
            new MaxTeams(model.MaxTeams),
            new Money(model.PrizePool),
            bracket);

        if (updated)
            await tournamentRepository.UpdateAsync(tournament, cancellationToken);

        return true;
    }

    public async Task<bool> DeleteModelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tournament = await tournamentRepository.GetByIdAsync(id, cancellationToken);
        if (tournament is null)
            return false;

        await tournamentRepository.DeleteAsync(tournament, cancellationToken);
        return true;
    }

    public async Task<bool> RegisterTeamAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tournament = await tournamentRepository.GetByIdAsync(id, cancellationToken);
        if (tournament is null || !tournament.RegisterTeam())
            return false;

        await tournamentRepository.UpdateAsync(tournament, cancellationToken);
        return true;
    }

    public async Task<bool> UnregisterTeamAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tournament = await tournamentRepository.GetByIdAsync(id, cancellationToken);
        if (tournament is null || !tournament.UnregisterTeam())
            return false;

        await tournamentRepository.UpdateAsync(tournament, cancellationToken);
        return true;
    }
}
