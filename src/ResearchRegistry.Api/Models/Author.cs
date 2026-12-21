namespace ResearchRegistry.Api.Models;

public class Author
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Affiliation { get; set; }
    public string? Orcid { get; set; }

    public ICollection<PublicationAuthor> Publications { get; set; } = new List<PublicationAuthor>();
}
