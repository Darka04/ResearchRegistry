using ResearchRegistry.Api.Models;

namespace ResearchRegistry.Api.Dtos;

/// <summary>Преобразование сущностей БД в DTO ответов.</summary>
public static class Mappings
{
    public static AuthorResponse ToResponse(this Author a) =>
        new(a.Id, a.FullName, a.Affiliation, a.Orcid, a.Publications.Count);

    public static PublicationResponse ToResponse(this Publication p) =>
        new(
            p.Id,
            p.Title,
            p.Abstract,
            p.Year,
            p.Doi,
            p.Journal,
            p.CreatedAt,
            p.Authors
                .Select(pa => new AuthorShortResponse(pa.Author.Id, pa.Author.FullName))
                .OrderBy(a => a.Id)
                .ToList(),
            p.CitedBy.Count);

    public static CitationResponse ToResponse(this Citation c) =>
        new(
            c.Id,
            c.CitingPublicationId,
            c.CitingPublication.Title,
            c.CitedPublicationId,
            c.CitedPublication.Title,
            c.CreatedAt);
}
