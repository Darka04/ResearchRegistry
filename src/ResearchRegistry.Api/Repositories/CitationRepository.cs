using Microsoft.EntityFrameworkCore;
using ResearchRegistry.Api.Data;
using ResearchRegistry.Api.Models;

namespace ResearchRegistry.Api.Repositories;

public class CitationRepository(AppDbContext db) : ICitationRepository
{
    private IQueryable<Citation> WithPublications() =>
        db.Citations.Include(c => c.CitingPublication).Include(c => c.CitedPublication);

    public Task<Citation?> GetByIdAsync(int id, CancellationToken ct) =>
        WithPublications().FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> ExistsAsync(int citingId, int citedId, CancellationToken ct) =>
        db.Citations.AnyAsync(c => c.CitingPublicationId == citingId && c.CitedPublicationId == citedId, ct);

    public Task<List<Citation>> GetCitedByAsync(int publicationId, CancellationToken ct) =>
        WithPublications()
            .AsNoTracking()
            .Where(c => c.CitedPublicationId == publicationId)
            .OrderBy(c => c.Id)
            .ToListAsync(ct);

    public Task<List<Citation>> GetReferencesAsync(int publicationId, CancellationToken ct) =>
        WithPublications()
            .AsNoTracking()
            .Where(c => c.CitingPublicationId == publicationId)
            .OrderBy(c => c.Id)
            .ToListAsync(ct);

    public async Task AddAsync(Citation citation, CancellationToken ct)
    {
        db.Citations.Add(citation);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Citation citation, CancellationToken ct)
    {
        db.Citations.Remove(citation);
        await db.SaveChangesAsync(ct);
    }
}
