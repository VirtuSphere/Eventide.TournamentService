using AutoMapper;
using TournamentService.Application.Models.Tournament;
using TournamentService.Application.Services;
using TournamentService.Application.Services.Abstractions;
using TournamentService.Application.Services.Mapping;
using TournamentService.Domain;
using TournamentService.Domain.Enumes;
using TournamentService.Domain.Repositories.Abstractions.Base;
using TournamentService.Domain.Repositories.Abstractions.Repositories;
using TournamentService.ValueObjects;

namespace TournamentService.Tests;

public sealed class TournamentApplicationServiceTests
{
    [Fact]
    public async Task GetModelsAsync_and_GetModelByIdAsync_return_mapped_tournaments()
    {
        var fixture = await Fixture.CreateAsync();
        var created = await fixture.CreateTournamentAsync();

        var all = await fixture.Service.GetModelsAsync();
        var found = await fixture.Service.GetModelByIdAsync(created.Id);
        var missing = await fixture.Service.GetModelByIdAsync(Guid.NewGuid());

        Assert.Single(all);
        Assert.Equal(created, all.Single());
        Assert.Equal(created, found);
        Assert.Null(missing);
    }

    [Fact]
    public async Task CreateModelAsync_returns_null_when_organizer_or_bracket_is_missing()
    {
        var fixture = await Fixture.CreateAsync();
        var request = fixture.CreateRequest();

        var missingOrganizer = request with { OrganizerId = Guid.NewGuid() };
        var missingBracket = request with { BracketId = Guid.NewGuid() };

        Assert.Null(await fixture.Service.CreateModelAsync(missingOrganizer));
        Assert.Null(await fixture.Service.CreateModelAsync(missingBracket));
        Assert.Empty(fixture.Tournaments.Items);
    }

    [Fact]
    public async Task CreateModelAsync_creates_tournament_with_organizer_and_bracket()
    {
        var fixture = await Fixture.CreateAsync();

        var created = await fixture.CreateTournamentAsync();

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal(fixture.Organizer.Id, created.OrganizerId);
        Assert.Equal(fixture.Bracket.Id, created.BracketId);
        Assert.Equal("Autumn Cup", created.TournamentName);
        Assert.Equal(TournamentStatus.RegistrationOpen, created.Status);
        Assert.Single(fixture.Tournaments.Items);
    }

    [Fact]
    public async Task UpdateModelAsync_handles_missing_entities_and_persists_changes()
    {
        var fixture = await Fixture.CreateAsync();
        var created = await fixture.CreateTournamentAsync();

        Assert.False(await fixture.Service.UpdateModelAsync(created with { Id = Guid.NewGuid() }));
        Assert.False(await fixture.Service.UpdateModelAsync(created with { BracketId = Guid.NewGuid() }));

        var changed = created with
        {
            TournamentName = "Winter Cup",
            Game = "Go Chess",
            Status = TournamentStatus.RegistrationOpen
        };
        Assert.True(await fixture.Service.UpdateModelAsync(changed));
        Assert.Equal(1, fixture.Tournaments.UpdateCount);
        Assert.Equal("Winter Cup", (await fixture.Service.GetModelByIdAsync(created.Id))!.TournamentName);
        Assert.Equal(TournamentStatus.RegistrationOpen,
            (await fixture.Service.GetModelByIdAsync(created.Id))!.Status);
    }

    [Fact]
    public async Task UpdateModelAsync_does_not_persist_when_domain_state_is_unchanged()
    {
        var fixture = await Fixture.CreateAsync();
        var created = await fixture.CreateTournamentAsync();

        Assert.True(await fixture.Service.UpdateModelAsync(created));
        Assert.Equal(0, fixture.Tournaments.UpdateCount);
    }

    [Fact]
    public async Task DeleteModelAsync_deletes_existing_tournament_only()
    {
        var fixture = await Fixture.CreateAsync();
        var created = await fixture.CreateTournamentAsync();

        Assert.False(await fixture.Service.DeleteModelAsync(Guid.NewGuid()));
        Assert.True(await fixture.Service.DeleteModelAsync(created.Id));
        Assert.Empty(fixture.Tournaments.Items);
    }

    [Fact]
    public async Task RegisterTeamAsync_accepts_new_tournaments_and_rejects_closed_tournaments()
    {
        var fixture = await Fixture.CreateAsync();
        var created = await fixture.CreateTournamentAsync();

        Assert.False(await fixture.Service.RegisterTeamAsync(Guid.NewGuid()));
        Assert.True(await fixture.Service.RegisterTeamAsync(created.Id));
        Assert.Equal((byte)1, (await fixture.Service.GetModelByIdAsync(created.Id))!.RegisteredTeamsCount);

        await fixture.Service.UpdateModelAsync(created with { Status = TournamentStatus.RegistrationClosed });
        Assert.False(await fixture.Service.RegisterTeamAsync(created.Id));
        Assert.Equal(2, fixture.Tournaments.UpdateCount);
    }

    [Fact]
    public async Task RegisterTeamAsync_rejects_full_tournament()
    {
        var fixture = await Fixture.CreateAsync();
        var created = await fixture.CreateTournamentAsync();
        await fixture.Service.UpdateModelAsync(created with { Status = TournamentStatus.RegistrationOpen });

        Assert.True(await fixture.Service.RegisterTeamAsync(created.Id));
        Assert.True(await fixture.Service.RegisterTeamAsync(created.Id));
        var updateCount = fixture.Tournaments.UpdateCount;

        Assert.False(await fixture.Service.RegisterTeamAsync(created.Id));
        Assert.Equal(updateCount, fixture.Tournaments.UpdateCount);
    }

    [Fact]
    public async Task UnregisterTeamAsync_rejects_missing_or_empty_tournament_and_updates_registered_tournament()
    {
        var fixture = await Fixture.CreateAsync();
        var created = await fixture.CreateTournamentAsync();

        Assert.False(await fixture.Service.UnregisterTeamAsync(Guid.NewGuid()));
        Assert.False(await fixture.Service.UnregisterTeamAsync(created.Id));
        Assert.Equal(0, fixture.Tournaments.UpdateCount);

        await fixture.Service.UpdateModelAsync(created with { Status = TournamentStatus.RegistrationOpen });
        Assert.True(await fixture.Service.RegisterTeamAsync(created.Id));

        Assert.True(await fixture.Service.UnregisterTeamAsync(created.Id));
        Assert.Equal((byte)0, (await fixture.Service.GetModelByIdAsync(created.Id))!.RegisteredTeamsCount);
    }

    private sealed class Fixture
    {
        private readonly FakeOrganizerRepository _organizers = new();
        private readonly FakeBracketRepository _brackets = new();
        public FakeTournamentRepository Tournaments { get; } = new();
        public ITournamentApplicationService Service { get; }
        public Organizer Organizer { get; } = new(new UserName("organizer"));
        public Bracket Bracket { get; } = new(Guid.NewGuid());

        private Fixture()
        {
            var mapperConfiguration = new MapperConfiguration(
                configuration => configuration.AddProfile<ApplicationProfile>());
            Service = new TournamentApplicationService(
                Tournaments,
                _organizers,
                _brackets,
                mapperConfiguration.CreateMapper());
        }

        public static async Task<Fixture> CreateAsync()
        {
            var fixture = new Fixture();
            await fixture._organizers.AddAsync(fixture.Organizer);
            await fixture._brackets.AddAsync(fixture.Bracket);
            return fixture;
        }

        public CreateTournamentModel CreateRequest()
            => new(
                Organizer.Id,
                "Autumn Cup",
                "Chess",
                DateTime.UtcNow.AddDays(10),
                DateTime.UtcNow.AddDays(11),
                TournamentFormat.SWISS,
                2,
                100,
                Bracket.Id);

        public async Task<TournamentModel> CreateTournamentAsync()
            => (await Service.CreateModelAsync(CreateRequest()))!;
    }

    private class FakeRepository<TEntity> : IRepository<TEntity, Guid>
        where TEntity : TournamentService.Domain.Base.Entity<Guid>
    {
        private readonly Dictionary<Guid, TEntity> _items = [];

        public IReadOnlyCollection<TEntity> Items => _items.Values.ToList();
        public int UpdateCount { get; private set; }

        public Task<IReadOnlyCollection<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyCollection<TEntity>>(Items);

        public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(_items.GetValueOrDefault(id));

        public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(_items.ContainsKey(id));

        public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            _items.Add(entity.Id, entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            _items[entity.Id] = entity;
            UpdateCount++;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            _items.Remove(entity.Id);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeTournamentRepository : FakeRepository<Tournament>, ITournamentRepository
    {
    }

    private sealed class FakeBracketRepository : FakeRepository<Bracket>, IBracketRepository
    {
    }
}
