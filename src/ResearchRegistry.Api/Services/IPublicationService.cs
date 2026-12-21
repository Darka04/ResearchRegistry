using ResearchRegistry.Api.Dtos;

namespace ResearchRegistry.Api.Services;

public interface IPublicationService
{
    Task<PagedResult<PublicationResponse>> GetAllAsync(PublicationQuery query, CancellationToken ct);
    Task<PublicationResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<PublicationResponse> CreateAsync(PublicationRequest request, CancellationToken ct);
    Task<PublicationResponse> UpdateAsync(int id, PublicationRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
