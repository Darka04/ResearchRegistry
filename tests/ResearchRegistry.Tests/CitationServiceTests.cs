using Moq;
using ResearchRegistry.Api.Dtos;
using ResearchRegistry.Api.Infrastructure;
using ResearchRegistry.Api.Models;
using ResearchRegistry.Api.Repositories;
using ResearchRegistry.Api.Services;

namespace ResearchRegistry.Tests;

public class CitationServiceTests
{
    private readonly Mock<ICitationRepository> _citations = new();
    private readonly Mock<IPublicationRepository> _publications = new();

    private CitationService CreateSut() => new(_citations.Object, _publications.Object);

    private void SetupPublication(int id, int year) =>
        _publications.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Publication { Id = id, Year = year, Title = $"Публикация {id}" });

    [Fact]
    public async Task Create_Throws_BadRequest_ForSelfCitation()
    {
        await Assert.ThrowsAsync<BadRequestException>(() =>
            CreateSut().CreateAsync(
                new CitationRequest { CitingPublicationId = 1, CitedPublicationId = 1 },
                CancellationToken.None));
    }

    [Fact]
    public async Task Create_Throws_NotFound_WhenPublicationMissing()
    {
        SetupPublication(1, 2022);
        _publications.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Publication?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateSut().CreateAsync(
                new CitationRequest { CitingPublicationId = 1, CitedPublicationId = 99 },
                CancellationToken.None));
    }

    [Fact]
    public async Task Create_Throws_BadRequest_WhenCitingPublicationIsOlder()
    {
        SetupPublication(1, 2010);
        SetupPublication(2, 2020);

        await Assert.ThrowsAsync<BadRequestException>(() =>
            CreateSut().CreateAsync(
                new CitationRequest { CitingPublicationId = 1, CitedPublicationId = 2 },
                CancellationToken.None));
    }

    [Fact]
    public async Task Create_Throws_Conflict_WhenCitationAlreadyExists()
    {
        SetupPublication(2, 2022);
        SetupPublication(1, 2018);
        _citations.Setup(r => r.ExistsAsync(2, 1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateSut().CreateAsync(
                new CitationRequest { CitingPublicationId = 2, CitedPublicationId = 1 },
                CancellationToken.None));

        _citations.Verify(r => r.AddAsync(It.IsAny<Citation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_SavesCitation_AndReturnsTitles()
    {
        SetupPublication(2, 2022);
        SetupPublication(1, 2018);
        _citations.Setup(r => r.AddAsync(It.IsAny<Citation>(), It.IsAny<CancellationToken>()))
            .Callback<Citation, CancellationToken>((c, _) => c.Id = 15)
            .Returns(Task.CompletedTask);

        var result = await CreateSut().CreateAsync(
            new CitationRequest { CitingPublicationId = 2, CitedPublicationId = 1 },
            CancellationToken.None);

        Assert.Equal(15, result.Id);
        Assert.Equal("Публикация 2", result.CitingTitle);
        Assert.Equal("Публикация 1", result.CitedTitle);
    }

    [Fact]
    public async Task Create_AllowsCitingPublication_OfTheSameYear()
    {
        SetupPublication(1, 2020);
        SetupPublication(2, 2020);

        var result = await CreateSut().CreateAsync(
            new CitationRequest { CitingPublicationId = 1, CitedPublicationId = 2 },
            CancellationToken.None);

        Assert.Equal(1, result.CitingPublicationId);
    }

    [Fact]
    public async Task GetCitedBy_Throws_NotFound_WhenPublicationMissing()
    {
        _publications.Setup(r => r.ExistsAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateSut().GetCitedByAsync(7, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_Throws_NotFound_WhenCitationMissing()
    {
        _citations.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Citation?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateSut().DeleteAsync(3, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesCitation()
    {
        var citation = new Citation { Id = 4 };
        _citations.Setup(r => r.GetByIdAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(citation);

        await CreateSut().DeleteAsync(4, CancellationToken.None);

        _citations.Verify(r => r.DeleteAsync(citation, It.IsAny<CancellationToken>()), Times.Once);
    }
}
