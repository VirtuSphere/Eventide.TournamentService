using System.ComponentModel.DataAnnotations;
using TournamentService.Application.Models.Base;

namespace TournamentService.Application.Models.Organizer;

public record class CreateOrganizerModel(
    [Required, StringLength(100, MinimumLength = 2)] string UserName) : ICreateModel;
