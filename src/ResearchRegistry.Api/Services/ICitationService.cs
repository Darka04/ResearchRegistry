using ResearchRegistry.Api.Dtos;

namespace ResearchRegistry.Api.Services;

public interface ICitationService
{
    Task<CitationResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<CitationResponse>> GetCitedByAsync(int publicationId, CancellationToken ct);
    Task<IReadOnlyList<CitationResponse>> GetReferencesAsync(int publicationId, CancellationToken ct);
    Task<CitationResponse> CreateAsync(CitationRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
