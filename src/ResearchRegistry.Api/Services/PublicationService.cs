using ResearchRegistry.Api.Dtos;
using ResearchRegistry.Api.Infrastructure;
using ResearchRegistry.Api.Models;
using ResearchRegistry.Api.Repositories;

namespace ResearchRegistry.Api.Services;

public class PublicationService(IPublicationRepository publications, IAuthorRepository authors)
    : IPublicationService
{
    public async Task<PagedResult<PublicationResponse>> GetAllAsync(PublicationQuery query, CancellationToken ct)
    {
        var (items, total) = await publications.GetPagedAsync(
            query.Search, query.Year, query.Page, query.PageSize, ct);

        return new PagedResult<PublicationResponse>(
            items.Select(p => p.ToResponse()).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<PublicationResponse> GetByIdAsync(int id, CancellationToken ct) =>
        (await FindOrThrowAsync(id, ct)).ToResponse();

    public async Task<PublicationResponse> CreateAsync(PublicationRequest request, CancellationToken ct)
    {
        var foundAuthors = await LoadAuthorsAsync(request.AuthorIds, ct);

        var doi = NormalizeDoi(request.Doi);
        await EnsureDoiIsFreeAsync(doi, null, ct);

        var publication = new Publication
        {
            Title = request.Title.Trim(),
            Abstract = NormalizeText(request.Abstract),
            Year = request.Year,
            Doi = doi,
            Journal = NormalizeText(request.Journal),
            CreatedAt = DateTime.UtcNow,
            Authors = foundAuthors.Select(a => new PublicationAuthor { Author = a }).ToList()
        };

        await publications.AddAsync(publication, ct);
        return publication.ToResponse();
    }

    public async Task<PublicationResponse> UpdateAsync(int id, PublicationRequest request, CancellationToken ct)
    {
        var publication = await FindOrThrowAsync(id, ct);
        var foundAuthors = await LoadAuthorsAsync(request.AuthorIds, ct);

        var doi = NormalizeDoi(request.Doi);
        await EnsureDoiIsFreeAsync(doi, id, ct);

        publication.Title = request.Title.Trim();
        publication.Abstract = NormalizeText(request.Abstract);
        publication.Year = request.Year;
        publication.Doi = doi;
        publication.Journal = NormalizeText(request.Journal);

        SyncAuthors(publication, foundAuthors);

        await publications.UpdateAsync(publication, ct);
        return publication.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var publication = await FindOrThrowAsync(id, ct);
        await publications.DeleteAsync(publication, ct);
    }

    /// <summary>
    /// Приводит список авторов публикации к новому набору: удаляет лишних, добавляет недостающих.
    /// </summary>
    private static void SyncAuthors(Publication publication, List<Author> newAuthors)
    {
        var wantedIds = newAuthors.Select(a => a.Id).ToHashSet();

        var toRemove = publication.Authors.Where(pa => !wantedIds.Contains(pa.AuthorId)).ToList();
        foreach (var link in toRemove)
        {
            publication.Authors.Remove(link);
        }

        var existingIds = publication.Authors.Select(pa => pa.AuthorId).ToHashSet();
        foreach (var author in newAuthors.Where(a => !existingIds.Contains(a.Id)))
        {
            publication.Authors.Add(new PublicationAuthor { Author = author });
        }
    }

    private async Task<List<Author>> LoadAuthorsAsync(IEnumerable<int> authorIds, CancellationToken ct)
    {
        var ids = authorIds.Distinct().ToList();
        var found = await authors.GetByIdsAsync(ids, ct);

        var missing = ids.Except(found.Select(a => a.Id)).ToList();
        if (missing.Count > 0)
        {
            throw new BadRequestException($"Авторы не найдены: {string.Join(", ", missing)}.");
        }

        return found;
    }

    private async Task EnsureDoiIsFreeAsync(string? doi, int? excludeId, CancellationToken ct)
    {
        if (doi is not null && await publications.DoiExistsAsync(doi, excludeId, ct))
        {
            throw new ConflictException($"Публикация с DOI {doi} уже существует.");
        }
    }

    private async Task<Publication> FindOrThrowAsync(int id, CancellationToken ct) =>
        await publications.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Публикация с id={id} не найдена.");

    // DOI не чувствителен к регистру, храним в нижнем.
    private static string? NormalizeDoi(string? doi) =>
        string.IsNullOrWhiteSpace(doi) ? null : doi.Trim().ToLowerInvariant();

    private static string? NormalizeText(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
