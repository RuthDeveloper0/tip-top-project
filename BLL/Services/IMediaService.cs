using Microsoft.AspNetCore.Http;

namespace BLL.Services;

public interface IMediaService
{
    // שומר קובץ (סרטון) בתיקייה wwwroot/media/{folderName} ומחזיר את הנתיב היחסי שלו
    Task<string> SaveFileAsync(IFormFile file, string folderName);

    // (מוחק קובץ לפי הנתיב היחסי שלו אם הוא קיים)
    void DeleteFile(string? relativePath);
}