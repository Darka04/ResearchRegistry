using ResearchRegistry.Api.Dtos;
using ResearchRegistry.Api.Infrastructure;
using ResearchRegistry.Api.Models;
using ResearchRegistry.Api.Repositories;

namespace ResearchRegistry.Api.Services;

public class CitationService(ICitationRepository citations, IPublicationRepository publications)
    : ICitationService
{
    public async Task<CitationResponse> GetByIdAsync(int id, CancellationToken ct)
    {
        var citation = await citations.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Цитирование с id={id} не найдено.");
        return citation.ToResponse();
    }

    public async Task<IReadOnlyList<CitationResponse>> GetCitedByAsync(int publicationId, CancellationToken ct)
    {
        await EnsurePublicationExistsAsync(publicationId, ct);
        var list = await citations.GetCitedByAsync(publicationId, ct);
        return list.Select(c => c.ToResponse()).ToList();
    }

    public async Task<IReadOnlyList<CitationResponse>> GetReferencesAsync(int publicationId, CancellationToken ct)
    {
        await EnsurePublicationExistsAsync(publicationId, ct);
        var list = await citations.GetReferencesAsync(publicationId, ct);
        return list.Select(c => c.ToResponse()).ToList();
    }

    public async Task<CitationResponse> CreateAsync(CitationRequest request, CancellationToken ct)
    {
        if (request.CitingPublicationId == request.CitedPublicationId)
        {
            throw new BadRequestException("Публикация не может цитировать саму себя.");
        }

        var citing = await FindPublicationAsync(request.CitingPublicationId, ct);
        var cited = await FindPublicationAsync(request.CitedPublicationId, ct);

        if (citing.Year < cited.Year)
        {
            throw new BadRequestException(
                $"Публикация {citing.Year} года не может цитировать более позднюю публикацию {cited.Year} года.");
        }

        if (await citations.ExistsAsync(citing.Id, cited.Id, ct))
        {
            throw new ConflictException("Такое цитирование уже зарегистрировано.");
        }

        var citation = new Citation
        {
            CitingPublicationId = citing.Id,
            CitingPublication = citing,
            CitedPublicationId = cited.Id,
            CitedPublication = cited,
            CreatedAt = DateTime.UtcNow
        };

        await citations.AddAsync(citation, ct);
        return citation.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var citation = await citations.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Цитирование с id={id} не найдено.");
        await citations.DeleteAsync(citation, ct);
    }

    private async Task<Publication> FindPublicationAsync(int id, CancellationToken ct) =>
        await publications.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Публикация с id={id} не найдена.");

    private async Task EnsurePublicationExistsAsync(int id, CancellationToken ct)
    {
        if (!await publications.ExistsAsync(id, ct))
        {
            throw new NotFoundException($"Публикация с id={id} не найдена.");
        }
    }
}
