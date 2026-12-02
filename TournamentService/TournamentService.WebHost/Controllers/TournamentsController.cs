using Microsoft.AspNetCore.Mvc;
using TournamentService.Application.Models.Tournament;
using TournamentService.Application.Services.Abstractions;

namespace TournamentService.WebHost.Controllers;

[ApiController]
[Route("api/tournaments")]
public sealed class TournamentsController(ITournamentApplicationService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TournamentModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TournamentModel>>> GetAll(CancellationToken cancellationToken)
        => Ok(await service.GetModelsAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TournamentModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TournamentModel>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var tournament = await service.GetModelByIdAsync(id, cancellationToken);
        return tournament is null ? NotFound() : Ok(tournament);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TournamentModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TournamentModel>> Create(
        CreateTournamentModel model,
        CancellationToken cancellationToken)
    {
        try
        {
            var tournament = await service.CreateModelAsync(model, cancellationToken);
            if (tournament is null)
                return NotFound("Organizer or bracket was not found.");

            return CreatedAtAction(nameof(GetById), new { id = tournament.Id }, tournament);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, TournamentModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
            return BadRequest("The route id must match the tournament id.");

        try
        {
            var updated = await service.UpdateModelAsync(model, cancellationToken);
            return updated ? NoContent() : NotFound();
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPost("{id:guid}/teams/register")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterTeam(Guid id, CancellationToken cancellationToken)
    {
        var tournament = await service.GetModelByIdAsync(id, cancellationToken);
        if (tournament is null)
            return NotFound();

        return await service.RegisterTeamAsync(id, cancellationToken)
            ? NoContent()
            : Conflict("The tournament is not open for registration or its team limit is reached.");
    }

    [HttpPost("{id:guid}/teams/unregister")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UnregisterTeam(Guid id, CancellationToken cancellationToken)
    {
        var tournament = await service.GetModelByIdAsync(id, cancellationToken);
        if (tournament is null)
            return NotFound();

        return await service.UnregisterTeamAsync(id, cancellationToken)
            ? NoContent()
            : Conflict("No registered teams can be removed.");
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => await service.DeleteModelAsync(id, cancellationToken)
            ? NoContent()
            : NotFound();
}
