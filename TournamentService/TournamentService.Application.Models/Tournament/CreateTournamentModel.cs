using System.ComponentModel.DataAnnotations;
using TournamentService.Application.Models.Base;
using TournamentService.Domain.Enumes;

namespace TournamentService.Application.Models.Tournament;

public record class CreateTournamentModel(
    Guid OrganizerId,
    [Required, StringLength(200, MinimumLength = 3)] string TournamentName,
    [Required, StringLength(100, MinimumLength = 1)] string Game,
    DateTime StartDate,
    DateTime EndDate,
    [EnumDataType(typeof(TournamentFormat))] TournamentFormat TournamentFormat,
    [Range(1, 255)] byte MaxTeams,
    [Range(typeof(decimal), "0", "79228162514264337593543950335")] decimal PrizePool,
    Guid BracketId) : ICreateModel;
