using Microsoft.AspNetCore.Mvc;
using ResearchRegistry.Api.Dtos;
using ResearchRegistry.Api.Services;

namespace ResearchRegistry.Api.Controllers;

[ApiController]
[Route("api/citations")]
[Produces("application/json")]
public class CitationsController(ICitationService service) : ControllerBase
{
    /// <summary>Цитирование по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CitationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CitationResponse>> GetById(int id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, ct));

    /// <summary>Зарегистрировать цитирование: одна публикация ссылается на другую.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(CitationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CitationResponse>> Create(
        [FromBody] CitationRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Удалить цитирование.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
