using AutoMapper;
using TournamentService.Application.Models.Bracket;
using TournamentService.Application.Services;
using TournamentService.Application.Services.Mapping;
using TournamentService.Domain;
using TournamentService.Domain.Repositories.Abstractions.Repositories;

namespace TournamentService.Tests;

public sealed class BracketApplicationServiceTests
{
    [Fact]
    public async Task Read_update_and_delete_methods_handle_existing_and_missing_brackets()
    {
        var repository = new FakeBracketRepository();
        var configuration = new MapperConfiguration(
            options => options.AddProfile<ApplicationProfile>());
        var service = new BracketApplicationService(repository, configuration.CreateMapper());
        var created = await service.CreateModelAsync(new CreateBracketModel());

        Assert.Single(await service.GetModelsAsync());
        Assert.Equal(created, await service.GetModelByIdAsync(created!.Id));
        Assert.Null(await service.GetModelByIdAsync(Guid.NewGuid()));
        Assert.True(await service.UpdateModelAsync(created));
        Assert.False(await service.UpdateModelAsync(new BracketModel(Guid.NewGuid())));
        Assert.False(await service.DeleteModelAsync(Guid.NewGuid()));
        Assert.True(await service.DeleteModelAsync(created.Id));
        Assert.Empty(await service.GetModelsAsync());
    }

    [Fact]
    public async Task CreateModelAsync_generates_and_persists_bracket_id()
    {
        var repository = new FakeBracketRepository();
        var configuration = new MapperConfiguration(
            options => options.AddProfile<ApplicationProfile>());
        var service = new BracketApplicationService(repository, configuration.CreateMapper());

        var created = await service.CreateModelAsync(new CreateBracketModel());

        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Contains(repository.Items, bracket => bracket.Id == created.Id);
    }

    private sealed class FakeBracketRepository : IBracketRepository
    {
        private readonly Dictionary<Guid, Bracket> _brackets = [];

        public IReadOnlyCollection<Bracket> Items => _brackets.Values.ToList();

        public Task<IReadOnlyCollection<Bracket>> GetAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyCollection<Bracket>>(Items);

        public Task<Bracket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(_brackets.GetValueOrDefault(id));

        public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(_brackets.ContainsKey(id));

        public Task AddAsync(Bracket entity, CancellationToken cancellationToken = default)
        {
            _brackets.Add(entity.Id, entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Bracket entity, CancellationToken cancellationToken = default)
        {
            _brackets[entity.Id] = entity;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Bracket entity, CancellationToken cancellationToken = default)
        {
            _brackets.Remove(entity.Id);
            return Task.CompletedTask;
        }
    }
}
