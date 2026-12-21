using ResearchRegistry.Api.Models;

namespace ResearchRegistry.Api.Repositories;

public interface IPublicationRepository
{
    Task<(List<Publication> Items, int Total)> GetPagedAsync(
        string? search, int? year, int page, int pageSize, CancellationToken ct);

    Task<Publication?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> ExistsAsync(int id, CancellationToken ct);
    Task<bool> DoiExistsAsync(string doi, int? excludeId, CancellationToken ct);

    Task AddAsync(Publication publication, CancellationToken ct);
    Task UpdateAsync(Publication publication, CancellationToken ct);
    Task DeleteAsync(Publication publication, CancellationToken ct);
}
