using Microsoft.AspNetCore.Http;
using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Tip_Top.Tests.Services;

public class TipServiceTests
{
    private readonly Mock<ITipsRepository> _repoMock;   
    private readonly Mock<IMediaService> _mediaMock;

    private readonly IMapper _mapper;
    private readonly TipService _service;

    public TipServiceTests()
    {
        _repoMock = new Mock<ITipsRepository>();

        var config = new MapperConfiguration(
            cfg => cfg.AddProfile<MappingProfile>(),
            NullLoggerFactory.Instance);
        _mapper = config.CreateMapper();

        _mediaMock = new Mock<IMediaService>();
        _service = new TipService(_repoMock.Object, _mapper, _mediaMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_TipExists_ReturnsTip()
    {
        // Arrange
        _repoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Tip { TipId = 1, Title = "טיפ לדוגמה", CategoryId = 2, UserId = 3 });

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.TipId);
        Assert.Equal("טיפ לדוגמה", result.Title);
    }

    // טיף לא קיים – השירות מחזיר null
    [Fact]
    public async Task GetByIdAsync_TipNotFound_ReturnsNull()
    {
        // Arrange
        _repoMock
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Tip?)null);

        // Act
        var result = await _service.GetByIdAsync(99);

        // Assert
        Assert.Null(result);
    }

    // טיף חדש מתחיל עם 0 צפיות ו־0 דירוג, ונשמר פעם אחת
    [Fact]
    public async Task CreateAsync_NewTip_StartsWithZeroCountersAndCallsRepositoryOnce()
    {
        // Arrange
        var dto = new CreateTipDTO
        {
            CategoryId = 1,
            UserId = 5,
            Title = "ניקוי כלי כסף",
            Description = "משחה של סודה לשתייה ומים",
            MediaType = "image"
        };

        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Tip>()))
            .ReturnsAsync((Tip t) => t);

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.Equal("ניקוי כלי כסף", result.Title);
        Assert.Equal(0, result.ViewCount);
        Assert.Equal(0, result.RatingCount);
        Assert.Equal(0m, result.RatingAvg);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Tip>()), Times.Once);
    }

    // עדכון משנה רק את השדות שנשלחו, ושאר השדות נשארים
    [Fact]
    public async Task UpdateAsync_TipExists_ChangesOnlySentFields()
    {
        // Arrange
        var existing = new Tip { TipId = 4, Title = "כותרת ישנה", Description = "תיאור מקורי" };
        _repoMock.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(existing);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Tip>())).ReturnsAsync((Tip t) => t);

        var dto = new UpdateTipDTO { Title = "כותרת חדשה" }; // את התיאור לא שולחים

        // Act
        var result = await _service.UpdateAsync(4, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("כותרת חדשה", result.Title);
        Assert.Equal("תיאור מקורי", result.Description);
    }

    // עדכון טיף שלא קיים – מחזיר null ולא מנסה לשמור
    [Fact]
    public async Task UpdateAsync_TipNotFound_ReturnsNullAndDoesNotSave()
    {
        // Arrange
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Tip?)null);

        // Act
        var result = await _service.UpdateAsync(99, new UpdateTipDTO { Title = "משהו" });

        // Assert
        Assert.Null(result);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Tip>()), Times.Never);
    }

    // מחיקה – השירות מחזיר את מה שה־Repository החזיר
    [Fact]
    public async Task DeleteAsync_TipExists_ReturnsTrue()
    {
        // Arrange
        _repoMock.Setup(r => r.DeleteAsync(7)).ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(7);

        // Assert
        Assert.True(result);
    }

    // הנצפים ביותר – השירות מעביר ל־Repository את המספר שביקשו
    [Fact]
    public async Task GetMostViewedAsync_PassesCountToRepository()
    {
        // Arrange
        _repoMock
            .Setup(r => r.GetMostViewedAsync(5))
            .ReturnsAsync(new List<Tip> { new Tip { TipId = 1 }, new Tip { TipId = 2 } });

        // Act
        var result = await _service.GetMostViewedAsync(5);

        // Assert
        Assert.Equal(2, result.Count);
        _repoMock.Verify(r => r.GetMostViewedAsync(5), Times.Once);
    }

    [Fact]
    public async Task SearchByTitleAsync_TitleNotFound_ReturnsEmptyList()
    {
        // Arrange
        _repoMock
            .Setup(r => r.SearchByTitleAsync("hello"))
            .ReturnsAsync(new List<Tip> { });

        // Act
        var result = await _service.SearchByTitleAsync("hello");

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
        _repoMock.Verify(r => r.SearchByTitleAsync("hello"), Times.Once);
    }

    // העלאת טיף עם סרטון – הנתיב שהחזיר MediaService נשמר בטיף
    [Fact]
    public async Task CreateWithVideoAsync_ValidVideo_SavesTipWithVideoPath()
    {
        // Arrange
        var dto = new CreateTipDTO { CategoryId = 1, UserId = 5, Title = "טיף עם סרטון", Description = "תיאור" };
        var video = new Mock<IFormFile>().Object;

        _mediaMock
            .Setup(m => m.SaveFileAsync(video, "tips"))
            .ReturnsAsync("media/tips/abc.mp4");
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Tip>()))
            .ReturnsAsync((Tip t) => t);

        // Act
        var result = await _service.CreateWithVideoAsync(dto, video);

        // Assert
        Assert.Equal("media/tips/abc.mp4", result.MediaPath);
        Assert.Equal("video", result.MediaType);
        _mediaMock.Verify(m => m.SaveFileAsync(video, "tips"), Times.Once);
    }
}