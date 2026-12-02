using Microsoft.AspNetCore.Mvc;
using TournamentService.Application.Models.Bracket;
using TournamentService.Application.Services.Abstractions;

namespace TournamentService.WebHost.Controllers;

[ApiController]
[Route("api/brackets")]
public sealed class BracketsController(IBracketApplicationService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BracketModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<BracketModel>>> GetAll(CancellationToken cancellationToken)
        => Ok(await service.GetModelsAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BracketModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BracketModel>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var bracket = await service.GetModelByIdAsync(id, cancellationToken);
        return bracket is null ? NotFound() : Ok(bracket);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BracketModel), StatusCodes.Status201Created)]
    public async Task<ActionResult<BracketModel>> Create(
        CancellationToken cancellationToken)
    {
        var bracket = await service.CreateModelAsync(new CreateBracketModel(), cancellationToken);
        if (bracket is null)
            return Conflict("A bracket with this id already exists.");

        return CreatedAtAction(nameof(GetById), new { id = bracket.Id }, bracket);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, BracketModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
            return BadRequest("The route id must match the bracket id.");

        return await service.UpdateModelAsync(model, cancellationToken)
            ? NoContent()
            : NotFound();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => await service.DeleteModelAsync(id, cancellationToken)
            ? NoContent()
            : NotFound();
}
