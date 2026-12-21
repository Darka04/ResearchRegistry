namespace ResearchRegistry.Api.Models;

public class Publication
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Abstract { get; set; }
    public int Year { get; set; }
    public string? Doi { get; set; }
    public string? Journal { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PublicationAuthor> Authors { get; set; } = new List<PublicationAuthor>();

    /// <summary>Цитирования, где эта публикация ссылается на другие.</summary>
    public ICollection<Citation> References { get; set; } = new List<Citation>();

    /// <summary>Цитирования, где на эту публикацию ссылаются другие.</summary>
    public ICollection<Citation> CitedBy { get; set; } = new List<Citation>();
}
