using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace BLL.Services;

public class MediaService : IMediaService
{
    private readonly IWebHostEnvironment _env;

    public MediaService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string> SaveFileAsync(IFormFile file, string folderName)
    {
        // בדיקה שנשלח קובץ
        if (file == null || file.Length == 0)
            throw new ArgumentException("לא נבחר קובץ");

        // יצירת התיקייה, אם היא עוד לא קיימת
        var folderPath = Path.Combine(_env.WebRootPath, "media", folderName);
        Directory.CreateDirectory(folderPath);

        // (שם אקראי לקובץ שומרים על הסיומת המקורית)
        var extension = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid()}{extension}";
        var fullPath = Path.Combine(folderPath, fileName);

        // שמירת הקובץ בדיסק
        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // החזרת הנתיב היחסי – זה מה שנשמר בבסיס הנתונים
        return $"media/{folderName}/{fileName}";
    }

    public void DeleteFile(string? relativePath)
    {
        if (string.IsNullOrEmpty(relativePath))
            return;

        var fullPath = Path.Combine(_env.WebRootPath, relativePath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}