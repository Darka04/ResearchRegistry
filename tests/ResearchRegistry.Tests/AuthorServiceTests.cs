using Moq;
using ResearchRegistry.Api.Dtos;
using ResearchRegistry.Api.Infrastructure;
using ResearchRegistry.Api.Models;
using ResearchRegistry.Api.Repositories;
using ResearchRegistry.Api.Services;

namespace ResearchRegistry.Tests;

public class AuthorServiceTests
{
    private const string Orcid = "0000-0002-1825-0097";

    private readonly Mock<IAuthorRepository> _repo = new();

    private AuthorService CreateSut() => new(_repo.Object);

    [Fact]
    public async Task GetById_Throws_NotFound_WhenAuthorMissing()
    {
        _repo.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Author?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateSut().GetByIdAsync(5, CancellationToken.None));
    }

    [Fact]
    public async Task GetById_ReturnsAuthor_WithPublicationsCount()
    {
        var author = new Author
        {
            Id = 1,
            FullName = "Анна Смирнова",
            Publications = new List<PublicationAuthor> { new(), new() }
        };
        _repo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(author);

        var result = await CreateSut().GetByIdAsync(1, CancellationToken.None);

        Assert.Equal("Анна Смирнова", result.FullName);
        Assert.Equal(2, result.PublicationsCount);
    }

    [Fact]
    public async Task Create_Throws_Conflict_WhenOrcidAlreadyUsed()
    {
        _repo.Setup(r => r.OrcidExistsAsync(Orcid, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new AuthorRequest { FullName = "Анна Смирнова", Orcid = Orcid };

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateSut().CreateAsync(request, CancellationToken.None));

        _repo.Verify(r => r.AddAsync(It.IsAny<Author>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_TrimsInput_AndSavesAuthor()
    {
        _repo.Setup(r => r.AddAsync(It.IsAny<Author>(), It.IsAny<CancellationToken>()))
            .Callback<Author, CancellationToken>((a, _) => a.Id = 7)
            .Returns(Task.CompletedTask);

        var request = new AuthorRequest { FullName = "  Анна Смирнова  ", Affiliation = "   ", Orcid = null };

        var result = await CreateSut().CreateAsync(request, CancellationToken.None);

        Assert.Equal(7, result.Id);
        Assert.Equal("Анна Смирнова", result.FullName);
        Assert.Null(result.Affiliation);
        _repo.Verify(r => r.AddAsync(It.IsAny<Author>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_Throws_NotFound_WhenAuthorMissing()
    {
        _repo.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Author?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateSut().UpdateAsync(3, new AuthorRequest { FullName = "Имя Фамилия" }, CancellationToken.None));
    }

    [Fact]
    public async Task Update_ChangesFields_AndSaves()
    {
        var author = new Author { Id = 2, FullName = "Старое имя" };
        _repo.Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(author);

        var result = await CreateSut().UpdateAsync(
            2, new AuthorRequest { FullName = "Новое имя", Affiliation = "КБТУ" }, CancellationToken.None);

        Assert.Equal("Новое имя", result.FullName);
        Assert.Equal("КБТУ", author.Affiliation);
        _repo.Verify(r => r.UpdateAsync(author, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_Throws_NotFound_WhenAuthorMissing()
    {
        _repo.Setup(r => r.GetByIdAsync(9, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Author?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateSut().DeleteAsync(9, CancellationToken.None));
    }

    [Fact]
    public async Task GetStats_ComputesTotalsAndHIndex()
    {
        _repo.Setup(r => r.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _repo.Setup(r => r.GetCitationCountsAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<int> { 10, 8, 5, 4, 3 });

        var stats = await CreateSut().GetStatsAsync(1, CancellationToken.None);

        Assert.Equal(5, stats.PublicationsCount);
        Assert.Equal(30, stats.TotalCitations);
        Assert.Equal(4, stats.HIndex);
    }

    [Fact]
    public async Task GetStats_Throws_NotFound_WhenAuthorMissing()
    {
        _repo.Setup(r => r.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateSut().GetStatsAsync(1, CancellationToken.None));
    }
}
