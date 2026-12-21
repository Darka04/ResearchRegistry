using Microsoft.EntityFrameworkCore;
using ResearchRegistry.Api.Data;
using ResearchRegistry.Api.Models;

namespace ResearchRegistry.Api.Repositories;

public class AuthorRepository(AppDbContext db) : IAuthorRepository
{
    public Task<List<Author>> GetAllAsync(CancellationToken ct) =>
        db.Authors
            .AsNoTracking()
            .Include(a => a.Publications)
            .OrderBy(a => a.FullName)
            .ToListAsync(ct);

    public Task<Author?> GetByIdAsync(int id, CancellationToken ct) =>
        db.Authors
            .Include(a => a.Publications)
            .FirstOrDefaultAsync(a => a.Id == id, ct);

    public Task<List<Author>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct) =>
        db.Authors.Where(a => ids.Contains(a.Id)).ToListAsync(ct);

    public Task<bool> ExistsAsync(int id, CancellationToken ct) =>
        db.Authors.AnyAsync(a => a.Id == id, ct);

    public Task<bool> OrcidExistsAsync(string orcid, int? excludeId, CancellationToken ct) =>
        db.Authors.AnyAsync(a => a.Orcid == orcid && (excludeId == null || a.Id != excludeId), ct);

    public Task<List<int>> GetCitationCountsAsync(int authorId, CancellationToken ct) =>
        db.PublicationAuthors
            .Where(pa => pa.AuthorId == authorId)
            .Select(pa => pa.Publication.CitedBy.Count())
            .ToListAsync(ct);

    public async Task AddAsync(Author author, CancellationToken ct)
    {
        db.Authors.Add(author);
        await db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Author author, CancellationToken ct) =>
        db.SaveChangesAsync(ct);

    public async Task DeleteAsync(Author author, CancellationToken ct)
    {
        db.Authors.Remove(author);
        await db.SaveChangesAsync(ct);
    }
}
