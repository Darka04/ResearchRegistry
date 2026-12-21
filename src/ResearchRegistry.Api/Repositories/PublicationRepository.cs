using Microsoft.EntityFrameworkCore;
using ResearchRegistry.Api.Data;
using ResearchRegistry.Api.Models;

namespace ResearchRegistry.Api.Repositories;

public class PublicationRepository(AppDbContext db) : IPublicationRepository
{
    public async Task<(List<Publication> Items, int Total)> GetPagedAsync(
        string? search, int? year, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Publications.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            // Экранируем спецсимволы LIKE, чтобы поиск был по подстроке
            var escaped = search.Trim()
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");
            var pattern = $"%{escaped}%";
            query = query.Where(p => EF.Functions.ILike(p.Title, pattern));
        }

        if (year.HasValue)
        {
            query = query.Where(p => p.Year == year.Value);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .Include(p => p.Authors).ThenInclude(pa => pa.Author)
            .Include(p => p.CitedBy)
            .AsSplitQuery()
            .OrderByDescending(p => p.Year)
            .ThenBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public Task<Publication?> GetByIdAsync(int id, CancellationToken ct) =>
        db.Publications
            .Include(p => p.Authors).ThenInclude(pa => pa.Author)
            .Include(p => p.CitedBy)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<bool> ExistsAsync(int id, CancellationToken ct) =>
        db.Publications.AnyAsync(p => p.Id == id, ct);

    public Task<bool> DoiExistsAsync(string doi, int? excludeId, CancellationToken ct) =>
        db.Publications.AnyAsync(p => p.Doi == doi && (excludeId == null || p.Id != excludeId), ct);

    public async Task AddAsync(Publication publication, CancellationToken ct)
    {
        db.Publications.Add(publication);
        await db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Publication publication, CancellationToken ct) =>
        db.SaveChangesAsync(ct);

    public async Task DeleteAsync(Publication publication, CancellationToken ct)
    {
        db.Publications.Remove(publication);
        await db.SaveChangesAsync(ct);
    }
}
