using Moq;
using ResearchRegistry.Api.Dtos;
using ResearchRegistry.Api.Infrastructure;
using ResearchRegistry.Api.Models;
using ResearchRegistry.Api.Repositories;
using ResearchRegistry.Api.Services;

namespace ResearchRegistry.Tests;

public class PublicationServiceTests
{
    private readonly Mock<IPublicationRepository> _publications = new();
    private readonly Mock<IAuthorRepository> _authors = new();

    private PublicationService CreateSut() => new(_publications.Object, _authors.Object);

    private static PublicationRequest ValidRequest(params int[] authorIds) => new()
    {
        Title = "  Основы графов цитирования ",
        Year = 2020,
        Doi = " 10.1000/ABC ",
        AuthorIds = authorIds.ToList()
    };

    private void SetupAuthors(params int[] ids) =>
        _authors.Setup(r => r.GetByIdsAsync(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ids.Select(i => new Author { Id = i, FullName = $"Автор {i}" }).ToList());

    [Fact]
    public async Task Create_Throws_BadRequest_WhenAuthorDoesNotExist()
    {
        SetupAuthors(1); // автор 2 в базе отсутствует

        var ex = await Assert.ThrowsAsync<BadRequestException>(
            () => CreateSut().CreateAsync(ValidRequest(1, 2), CancellationToken.None));

        Assert.Contains("2", ex.Message);
        _publications.Verify(r => r.AddAsync(It.IsAny<Publication>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_Throws_Conflict_WhenDoiAlreadyExists()
    {
        SetupAuthors(1);
        _publications.Setup(r => r.DoiExistsAsync("10.1000/abc", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateSut().CreateAsync(ValidRequest(1), CancellationToken.None));
    }

    [Fact]
    public async Task Create_NormalizesDoi_AndReturnsAuthors()
    {
        SetupAuthors(1, 2);
        _publications.Setup(r => r.AddAsync(It.IsAny<Publication>(), It.IsAny<CancellationToken>()))
            .Callback<Publication, CancellationToken>((p, _) => p.Id = 11)
            .Returns(Task.CompletedTask);

        var result = await CreateSut().CreateAsync(ValidRequest(1, 2, 2), CancellationToken.None);

        Assert.Equal(11, result.Id);
        Assert.Equal("Основы графов цитирования", result.Title);
        Assert.Equal("10.1000/abc", result.Doi);
        Assert.Equal(2, result.Authors.Count);
        Assert.Equal(0, result.CitationsCount);
    }

    [Fact]
    public async Task GetById_Throws_NotFound_WhenMissing()
    {
        _publications.Setup(r => r.GetByIdAsync(4, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Publication?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateSut().GetByIdAsync(4, CancellationToken.None));
    }

    [Fact]
    public async Task GetById_CountsCitations()
    {
        var publication = new Publication
        {
            Id = 1,
            Title = "Статья",
            Year = 2019,
            CitedBy = new List<Citation> { new(), new(), new() }
        };
        _publications.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(publication);

        var result = await CreateSut().GetByIdAsync(1, CancellationToken.None);

        Assert.Equal(3, result.CitationsCount);
    }

    [Fact]
    public async Task Update_ReplacesAuthors()
    {
        var oldAuthor = new Author { Id = 1, FullName = "Автор 1" };
        var publication = new Publication
        {
            Id = 5,
            Title = "Старое название",
            Year = 2000,
            Authors = new List<PublicationAuthor>
            {
                new() { PublicationId = 5, AuthorId = 1, Author = oldAuthor }
            }
        };
        _publications.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(publication);
        SetupAuthors(2, 3);

        var result = await CreateSut().UpdateAsync(5, ValidRequest(2, 3), CancellationToken.None);

        Assert.Equal(new[] { 2, 3 }, result.Authors.Select(a => a.Id).ToArray());
        Assert.Equal(2020, result.Year);
        _publications.Verify(r => r.UpdateAsync(publication, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_Throws_NotFound_WhenMissing()
    {
        _publications.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Publication?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateSut().UpdateAsync(5, ValidRequest(1), CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesPublication()
    {
        var publication = new Publication { Id = 8, Title = "Удаляемая" };
        _publications.Setup(r => r.GetByIdAsync(8, It.IsAny<CancellationToken>())).ReturnsAsync(publication);

        await CreateSut().DeleteAsync(8, CancellationToken.None);

        _publications.Verify(r => r.DeleteAsync(publication, It.IsAny<CancellationToken>()), Times.Once);
    }
}
