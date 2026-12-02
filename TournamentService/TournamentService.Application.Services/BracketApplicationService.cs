using AutoMapper;
using TournamentService.Application.Models.Bracket;
using TournamentService.Application.Services.Abstractions;
using TournamentService.Domain;
using TournamentService.Domain.Repositories.Abstractions.Repositories;

namespace TournamentService.Application.Services;

public sealed class BracketApplicationService(
    IBracketRepository repository,
    IMapper mapper) : IBracketApplicationService
{
    public async Task<IEnumerable<BracketModel>> GetModelsAsync(CancellationToken cancellationToken = default)
        => (await repository.GetAllAsync(cancellationToken)).Select(mapper.Map<BracketModel>);

    public async Task<BracketModel?> GetModelByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var bracket = await repository.GetByIdAsync(id, cancellationToken);
        return bracket is null ? null : mapper.Map<BracketModel>(bracket);
    }

    public async Task<BracketModel?> CreateModelAsync(CreateBracketModel information, CancellationToken cancellationToken = default)
    {
        var bracket = new Bracket(Guid.NewGuid());
        await repository.AddAsync(bracket, cancellationToken);
        return mapper.Map<BracketModel>(bracket);
    }

    public async Task<bool> UpdateModelAsync(BracketModel model, CancellationToken cancellationToken = default)
        => await repository.ExistsAsync(model.Id, cancellationToken);

    public async Task<bool> DeleteModelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var bracket = await repository.GetByIdAsync(id, cancellationToken);
        if (bracket is null)
            return false;

        await repository.DeleteAsync(bracket, cancellationToken);
        return true;
    }
}
