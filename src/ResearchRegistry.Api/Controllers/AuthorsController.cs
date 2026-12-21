using Microsoft.AspNetCore.Mvc;
using ResearchRegistry.Api.Dtos;
using ResearchRegistry.Api.Services;

namespace ResearchRegistry.Api.Controllers;

[ApiController]
[Route("api/authors")]
[Produces("application/json")]
public class AuthorsController(IAuthorService service) : ControllerBase
{
    /// <summary>Список всех авторов.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AuthorResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AuthorResponse>>> GetAll(CancellationToken ct) =>
        Ok(await service.GetAllAsync(ct));

    /// <summary>Автор по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AuthorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuthorResponse>> GetById(int id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, ct));

    /// <summary>Статистика автора: число публикаций, цитирований и h-индекс.</summary>
    [HttpGet("{id:int}/stats")]
    [ProducesResponseType(typeof(AuthorStatsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuthorStatsResponse>> GetStats(int id, CancellationToken ct) =>
        Ok(await service.GetStatsAsync(id, ct));

    /// <summary>Создать автора.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(AuthorResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthorResponse>> Create([FromBody] AuthorRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновить автора.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AuthorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthorResponse>> Update(
        int id, [FromBody] AuthorRequest request, CancellationToken ct) =>
        Ok(await service.UpdateAsync(id, request, ct));

    /// <summary>Удалить автора.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
