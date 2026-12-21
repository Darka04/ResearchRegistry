using ResearchRegistry.Api.Dtos;

namespace ResearchRegistry.Api.Services;

public interface IAuthorService
{
    Task<IReadOnlyList<AuthorResponse>> GetAllAsync(CancellationToken ct);
    Task<AuthorResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<AuthorStatsResponse> GetStatsAsync(int id, CancellationToken ct);
    Task<AuthorResponse> CreateAsync(AuthorRequest request, CancellationToken ct);
    Task<AuthorResponse> UpdateAsync(int id, AuthorRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
