using Microsoft.AspNetCore.Mvc;
using ResearchRegistry.Api.Dtos;
using ResearchRegistry.Api.Services;

namespace ResearchRegistry.Api.Controllers;

[ApiController]
[Route("api/publications")]
[Produces("application/json")]
public class PublicationsController(IPublicationService publications, ICitationService citations)
    : ControllerBase
{
    /// <summary>Список публикаций с поиском по названию, фильтром по году и пагинацией.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PublicationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<PublicationResponse>>> GetAll(
        [FromQuery] PublicationQuery query, CancellationToken ct) =>
        Ok(await publications.GetAllAsync(query, ct));

    /// <summary>Публикация по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PublicationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicationResponse>> GetById(int id, CancellationToken ct) =>
        Ok(await publications.GetByIdAsync(id, ct));

    /// <summary>Кто цитирует эту публикацию.</summary>
    [HttpGet("{id:int}/citations")]
    [ProducesResponseType(typeof(IReadOnlyList<CitationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<CitationResponse>>> GetCitedBy(int id, CancellationToken ct) =>
        Ok(await citations.GetCitedByAsync(id, ct));

    /// <summary>На какие публикации ссылается эта публикация (список литературы).</summary>
    [HttpGet("{id:int}/references")]
    [ProducesResponseType(typeof(IReadOnlyList<CitationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<CitationResponse>>> GetReferences(int id, CancellationToken ct) =>
        Ok(await citations.GetReferencesAsync(id, ct));

    /// <summary>Создать публикацию.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PublicationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PublicationResponse>> Create(
        [FromBody] PublicationRequest request, CancellationToken ct)
    {
        var created = await publications.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновить публикацию (включая список авторов).</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(PublicationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PublicationResponse>> Update(
        int id, [FromBody] PublicationRequest request, CancellationToken ct) =>
        Ok(await publications.UpdateAsync(id, request, ct));

    /// <summary>Удалить публикацию вместе с её цитированиями.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await publications.DeleteAsync(id, ct);
        return NoContent();
    }
}
