using ResearchRegistry.Api.Models;

namespace ResearchRegistry.Api.Repositories;

public interface IAuthorRepository
{
    Task<List<Author>> GetAllAsync(CancellationToken ct);
    Task<Author?> GetByIdAsync(int id, CancellationToken ct);
    Task<List<Author>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
    Task<bool> ExistsAsync(int id, CancellationToken ct);
    Task<bool> OrcidExistsAsync(string orcid, int? excludeId, CancellationToken ct);

    /// <summary>Количество цитирований каждой публикации автора.</summary>
    Task<List<int>> GetCitationCountsAsync(int authorId, CancellationToken ct);

    Task AddAsync(Author author, CancellationToken ct);
    Task UpdateAsync(Author author, CancellationToken ct);
    Task DeleteAsync(Author author, CancellationToken ct);
}
