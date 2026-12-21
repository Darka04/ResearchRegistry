using Microsoft.EntityFrameworkCore;
using ResearchRegistry.Api.Models;

namespace ResearchRegistry.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Publication> Publications => Set<Publication>();
    public DbSet<PublicationAuthor> PublicationAuthors => Set<PublicationAuthor>();
    public DbSet<Citation> Citations => Set<Citation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(e =>
        {
            e.ToTable("authors");
            e.Property(a => a.FullName).IsRequired().HasMaxLength(200);
            e.Property(a => a.Affiliation).HasMaxLength(200);
            e.Property(a => a.Orcid).HasMaxLength(19);
            e.HasIndex(a => a.Orcid).IsUnique();
        });

        modelBuilder.Entity<Publication>(e =>
        {
            e.ToTable("publications");
            e.Property(p => p.Title).IsRequired().HasMaxLength(500);
            e.Property(p => p.Abstract).HasMaxLength(5000);
            e.Property(p => p.Doi).HasMaxLength(200);
            e.Property(p => p.Journal).HasMaxLength(300);
            e.HasIndex(p => p.Doi).IsUnique();
        });

        modelBuilder.Entity<PublicationAuthor>(e =>
        {
            e.ToTable("publication_authors");
            e.HasKey(pa => new { pa.PublicationId, pa.AuthorId });

            e.HasOne(pa => pa.Publication)
                .WithMany(p => p.Authors)
                .HasForeignKey(pa => pa.PublicationId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(pa => pa.Author)
                .WithMany(a => a.Publications)
                .HasForeignKey(pa => pa.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Citation>(e =>
        {
            e.ToTable("citations");

            e.HasOne(c => c.CitingPublication)
                .WithMany(p => p.References)
                .HasForeignKey(c => c.CitingPublicationId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(c => c.CitedPublication)
                .WithMany(p => p.CitedBy)
                .HasForeignKey(c => c.CitedPublicationId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(c => new { c.CitingPublicationId, c.CitedPublicationId }).IsUnique();
        });
    }
}
