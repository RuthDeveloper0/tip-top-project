using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Tip_Top.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PasswordResetController : ControllerBase
{
    private readonly IResetPasswordService _service;

    public PasswordResetController(IResetPasswordService service) => _service = service;

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PasswordResetDTO>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    // בקשת איפוס. בעתיד הקוד יישלח במייל; כרגע הוא מוחזר כדי שאפשר יהיה לבדוק ב-Swagger
    [HttpPost("request")]
    public async Task<IActionResult> RequestReset(CreatePasswordResetDTO dto)
    {
        var token = await _service.CreateAsync(dto);
        return Ok(new { message = "אם הכתובת קיימת, נשלח אליה קישור לאיפוס", token });
    }

    [HttpPost("complete")]
    public async Task<IActionResult> Complete(CompletePasswordResetDTO dto)
    {
        var ok = await _service.CompleteAsync(dto);
        return ok ? Ok(new { message = "הסיסמה הוחלפה" })
                  : BadRequest(new { message = "הקישור שגוי, פג תוקף או כבר נוצל" });
    }
}