namespace ResearchRegistry.Api.Models;

public class Citation
{
    public int Id { get; set; }

    public int CitingPublicationId { get; set; }
    public Publication CitingPublication { get; set; } = null!;

    public int CitedPublicationId { get; set; }
    public Publication CitedPublication { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
