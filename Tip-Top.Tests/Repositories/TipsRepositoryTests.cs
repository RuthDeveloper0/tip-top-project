using DAL;
using DAL.Models;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Tip_Top.Tests.Repositories;

public class TipsRepositoryTests : IDisposable
{
    private readonly TipTopDbContext _context;
    private readonly TipsRepository _repo;
    private readonly Category _category;
    private readonly User _user;

    public TipsRepositoryTests()
    {
        // שם ייחודי לבסיס הנתונים – כל בדיקה מקבלת בסיס נתונים ריק משלה
        var options = new DbContextOptionsBuilder<TipTopDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new TipTopDbContext(options);
        _repo = new TipsRepository(_context);

        // לכל טיף צריך קטגוריה ומשתמש, ולכן יוצרים אותם מראש
        _category = new Category { Name = "ניקיון" };
        _user = new User { Username = "rachel", Email = "rachel@test.com", PasswordHash = "hash" };
        _context.Categories.Add(_category);
        _context.Users.Add(_user);
        _context.SaveChanges();
    }

    // פונקציית עזר: מוסיפה טיף לבסיס הנתונים
    private async Task<Tip> AddTipAsync(string title, int viewCount = 0)
    {
        var tip = new Tip
        {
            Title = title,
            Description = "תיאור",
            Category = _category,
            User = _user,
            ViewCount = viewCount
        };
        _context.Tips.Add(tip);
        await _context.SaveChangesAsync();
        return tip;
    }

    // הוספה – הטיף נשמר בבסיס הנתונים ומקבל מזהה
    [Fact]
    public async Task AddAsync_NewTip_SavesToDatabase()
    {
        // Arrange
        var tip = new Tip { Title = "טיף חדש", Description = "תיאור", Category = _category, User = _user };

        // Act
        var added = await _repo.AddAsync(tip);

        // Assert
        Assert.True(added.TipId > 0);
        Assert.Equal(1, await _context.Tips.CountAsync());
    }

    // שליפה לפי מזהה – מחזיר את הטיף יחד עם הקטגוריה שלו
    [Fact]
    public async Task GetByIdAsync_TipExists_ReturnsTipWithCategory()
    {
        // Arrange
        var tip = await AddTipAsync("טיף לבדיקה");

        // Act
        var result = await _repo.GetByIdAsync(tip.TipId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("טיף לבדיקה", result.Title);
        Assert.Equal("ניקיון", result.Category.Name);
    }

    // שליפה של טיף שלא קיים – מחזיר null
    [Fact]
    public async Task GetByIdAsync_TipNotFound_ReturnsNull()
    {
        // Act
        var result = await _repo.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    // מחיקה – הטיף נמחק מבסיס הנתונים
    [Fact]
    public async Task DeleteAsync_TipExists_RemovesTip()
    {
        // Arrange
        var tip = await AddTipAsync("טיף למחיקה");

        // Act
        var deleted = await _repo.DeleteAsync(tip.TipId);

        // Assert
        Assert.True(deleted);
        Assert.Equal(0, await _context.Tips.CountAsync());
    }

    // הנצפים ביותר – מסודרים מהכי נצפה, ורק כמה שביקשו
    [Fact]
    public async Task GetMostViewedAsync_ReturnsTipsOrderedByViews()
    {
        // Arrange
        await AddTipAsync("מעט צפיות", viewCount: 5);
        await AddTipAsync("הכי הרבה צפיות", viewCount: 50);
        await AddTipAsync("צפיות בינוניות", viewCount: 20);

        // Act
        var result = await _repo.GetMostViewedAsync(2);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("הכי הרבה צפיות", result[0].Title);
        Assert.Equal("צפיות בינוניות", result[1].Title);
    }

    // הגדלת מונה הצפיות – עולה ב־1
    [Fact]
    public async Task IncrementViewCountAsync_TipExists_AddsOneView()
    {
        // Arrange
        var tip = await AddTipAsync("טיף נצפה", viewCount: 3);

        // Act
        await _repo.IncrementViewCountAsync(tip.TipId);

        // Assert
        var updated = await _context.Tips.FindAsync(tip.TipId);
        Assert.Equal(4, updated!.ViewCount);
    }

    [Fact]
    public async Task DeleteAsync_TipNotFound_ReturnsFalse()
    {
        // Arrange
        await AddTipAsync("טיף קיים");

        // Act
        var deleted = await _repo.DeleteAsync(999);

        // Assert
        Assert.False(deleted);
        Assert.Equal(1, await _context.Tips.CountAsync());
    }
    // נקרא אוטומטית בסוף כל בדיקה
    public void Dispose()
    {
        _context.Dispose();
    }
}