using ResearchRegistry.Api.Dtos;
using ResearchRegistry.Api.Infrastructure;
using ResearchRegistry.Api.Models;
using ResearchRegistry.Api.Repositories;

namespace ResearchRegistry.Api.Services;

public class AuthorService(IAuthorRepository authors) : IAuthorService
{
    public async Task<IReadOnlyList<AuthorResponse>> GetAllAsync(CancellationToken ct)
    {
        var list = await authors.GetAllAsync(ct);
        return list.Select(a => a.ToResponse()).ToList();
    }

    public async Task<AuthorResponse> GetByIdAsync(int id, CancellationToken ct) =>
        (await FindOrThrowAsync(id, ct)).ToResponse();

    public async Task<AuthorStatsResponse> GetStatsAsync(int id, CancellationToken ct)
    {
        if (!await authors.ExistsAsync(id, ct))
        {
            throw NotFound(id);
        }

        var counts = await authors.GetCitationCountsAsync(id, ct);
        return new AuthorStatsResponse(id, counts.Count, counts.Sum(), HIndexCalculator.Calculate(counts));
    }

    public async Task<AuthorResponse> CreateAsync(AuthorRequest request, CancellationToken ct)
    {
        var orcid = Normalize(request.Orcid);
        await EnsureOrcidIsFreeAsync(orcid, null, ct);

        var author = new Author
        {
            FullName = request.FullName.Trim(),
            Affiliation = Normalize(request.Affiliation),
            Orcid = orcid
        };

        await authors.AddAsync(author, ct);
        return author.ToResponse();
    }

    public async Task<AuthorResponse> UpdateAsync(int id, AuthorRequest request, CancellationToken ct)
    {
        var author = await FindOrThrowAsync(id, ct);

        var orcid = Normalize(request.Orcid);
        await EnsureOrcidIsFreeAsync(orcid, id, ct);

        author.FullName = request.FullName.Trim();
        author.Affiliation = Normalize(request.Affiliation);
        author.Orcid = orcid;

        await authors.UpdateAsync(author, ct);
        return author.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var author = await FindOrThrowAsync(id, ct);
        await authors.DeleteAsync(author, ct);
    }

    private async Task<Author> FindOrThrowAsync(int id, CancellationToken ct) =>
        await authors.GetByIdAsync(id, ct) ?? throw NotFound(id);

    private async Task EnsureOrcidIsFreeAsync(string? orcid, int? excludeId, CancellationToken ct)
    {
        if (orcid is not null && await authors.OrcidExistsAsync(orcid, excludeId, ct))
        {
            throw new ConflictException($"Автор с ORCID {orcid} уже существует.");
        }
    }

    private static NotFoundException NotFound(int id) => new($"Автор с id={id} не найден.");

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
