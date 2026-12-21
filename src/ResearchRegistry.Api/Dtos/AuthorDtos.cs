using System.ComponentModel.DataAnnotations;

namespace ResearchRegistry.Api.Dtos;

/// <summary>Данные для создания или обновления автора.</summary>
public class AuthorRequest
{
    [Required(ErrorMessage = "ФИО обязательно.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "ФИО должно содержать от 2 до 200 символов.")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Место работы не длиннее 200 символов.")]
    public string? Affiliation { get; set; }

    [RegularExpression(@"^\d{4}-\d{4}-\d{4}-\d{3}[\dX]$",
        ErrorMessage = "ORCID должен иметь формат 0000-0000-0000-0000.")]
    public string? Orcid { get; set; }
}

public record AuthorResponse(int Id, string FullName, string? Affiliation, string? Orcid, int PublicationsCount);

public record AuthorShortResponse(int Id, string FullName);

/// <summary>Наукометрическая статистика автора.</summary>
public record AuthorStatsResponse(int AuthorId, int PublicationsCount, int TotalCitations, int HIndex);
