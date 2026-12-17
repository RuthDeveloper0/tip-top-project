using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Tip_Top.Controllers;
using Xunit;

namespace Tip_Top.Tests.Controllers;

public class TipsControllerTests
{
    private readonly Mock<ITipService> _serviceMock;
    private readonly TipsController _controller;

    public TipsControllerTests()
    {
        _serviceMock = new Mock<ITipService>();
        _controller = new TipsController(_serviceMock.Object);
    }

    // טיף קיים – מחזיר 200 OK עם הטיף
    [Fact]
    public async Task GetById_TipExists_ReturnsOkWithTip()
    {
        // Arrange
        var tip = new TipDTO { TipId = 1, Title = "טיפ לדוגמה" };
        _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(tip);

        // Act
        var result = await _controller.GetById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedTip = Assert.IsType<TipDTO>(okResult.Value);
        Assert.Equal(1, returnedTip.TipId);
    }

    // טיף לא קיים – מחזיר 404 NotFound
    [Fact]
    public async Task GetById_TipNotFound_ReturnsNotFound()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((TipDTO?)null);

        // Act
        var result = await _controller.GetById(99);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    // יצירת טיף – מחזיר 201 Created עם הפניה לטיף החדש
    [Fact]
    public async Task Create_ValidTip_ReturnsCreatedAtAction()
    {
        // Arrange
        var dto = new CreateTipDTO { CategoryId = 1, UserId = 5, Title = "טיף חדש", Description = "תיאור" };
        _serviceMock
            .Setup(s => s.CreateAsync(dto))
            .ReturnsAsync(new TipDTO { TipId = 10, Title = "טיף חדש" });

        // Act
        var result = await _controller.Create(dto);

        // Assert
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(TipsController.GetById), created.ActionName);
        Assert.Equal(10, created.RouteValues!["id"]);
    }

    // עדכון טיף שלא קיים – מחזיר 404
    [Fact]
    public async Task Update_TipNotFound_ReturnsNotFound()
    {
        // Arrange
        _serviceMock
            .Setup(s => s.UpdateAsync(99, It.IsAny<UpdateTipDTO>()))
            .ReturnsAsync((TipDTO?)null);

        // Act
        var result = await _controller.Update(99, new UpdateTipDTO { Title = "משהו" });

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    // מחיקה מוצלחת – מחזיר 204 NoContent
    [Fact]
    public async Task Delete_TipExists_ReturnsNoContent()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(3)).ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(3);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    // מחיקת טיף שלא קיים – מחזיר 404
    [Fact]
    public async Task Delete_TipNotFound_ReturnsNotFound()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(99)).ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(99);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetAll_TipsExist_ReturnsOkWithAllTips()
    {
        // Arrange
        var tips = new List<TipDTO>
        {
            new TipDTO { TipId = 1, Title = "טיף ראשון" },
            new TipDTO { TipId = 2, Title = "טיף שני" },
            new TipDTO { TipId = 3, Title = "טיף שלישי" }
        };
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(tips);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedTips = Assert.IsType<List<TipDTO>>(okResult.Value);
        Assert.Equal(3, returnedTips.Count);
        _serviceMock.Verify(s => s.GetAllAsync(), Times.Once);
    }
}