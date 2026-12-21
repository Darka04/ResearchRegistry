using ResearchRegistry.Api.Models;

namespace ResearchRegistry.Api.Repositories;

public interface ICitationRepository
{
    Task<Citation?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> ExistsAsync(int citingId, int citedId, CancellationToken ct);

    /// <summary>Цитирования, где публикация является цитируемой («кто на неё ссылается»).</summary>
    Task<List<Citation>> GetCitedByAsync(int publicationId, CancellationToken ct);

    /// <summary>Цитирования, где публикация является цитирующей («на кого она ссылается»).</summary>
    Task<List<Citation>> GetReferencesAsync(int publicationId, CancellationToken ct);

    Task AddAsync(Citation citation, CancellationToken ct);
    Task DeleteAsync(Citation citation, CancellationToken ct);
}
