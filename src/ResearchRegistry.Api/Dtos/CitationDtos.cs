using System.ComponentModel.DataAnnotations;

namespace ResearchRegistry.Api.Dtos;

/// <summary>Создаёт цитирование: «citing» ссылается на «cited».</summary>
public class CitationRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный ID цитирующей публикации.")]
    public int CitingPublicationId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный ID цитируемой публикации.")]
    public int CitedPublicationId { get; set; }
}

public record CitationResponse(
    int Id,
    int CitingPublicationId,
    string CitingTitle,
    int CitedPublicationId,
    string CitedTitle,
    DateTime CreatedAt);
