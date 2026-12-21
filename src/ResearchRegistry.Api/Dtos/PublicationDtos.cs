using System.ComponentModel.DataAnnotations;

namespace ResearchRegistry.Api.Dtos;

/// <summary>Данные для создания или обновления публикации.</summary>
public class PublicationRequest
{
    [Required(ErrorMessage = "Название обязательно.")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Название должно содержать от 3 до 500 символов.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(5000, ErrorMessage = "Аннотация не длиннее 5000 символов.")]
    public string? Abstract { get; set; }

    [Range(1500, 2100, ErrorMessage = "Год публикации должен быть от 1500 до 2100.")]
    public int Year { get; set; }

    [RegularExpression(@"^10\.\d{4,9}/\S+$", ErrorMessage = "DOI должен иметь формат 10.xxxx/идентификатор.")]
    [StringLength(200)]
    public string? Doi { get; set; }

    [StringLength(300, ErrorMessage = "Название журнала не длиннее 300 символов.")]
    public string? Journal { get; set; }

    [Required(ErrorMessage = "Укажите авторов.")]
    [MinLength(1, ErrorMessage = "У публикации должен быть хотя бы один автор.")]
    public List<int> AuthorIds { get; set; } = new();
}

/// <summary>Параметры фильтрации и пагинации списка публикаций.</summary>
public class PublicationQuery
{
    /// <summary>Поиск по подстроке в названии.</summary>
    [StringLength(200)]
    public string? Search { get; set; }

    [Range(1500, 2100, ErrorMessage = "Год должен быть от 1500 до 2100.")]
    public int? Year { get; set; }

    [Range(1, 10000, ErrorMessage = "Номер страницы должен быть от 1 до 10000.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "Размер страницы должен быть от 1 до 100.")]
    public int PageSize { get; set; } = 20;
}

public record PublicationResponse(
    int Id,
    string Title,
    string? Abstract,
    int Year,
    string? Doi,
    string? Journal,
    DateTime CreatedAt,
    IReadOnlyList<AuthorShortResponse> Authors,
    int CitationsCount);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
