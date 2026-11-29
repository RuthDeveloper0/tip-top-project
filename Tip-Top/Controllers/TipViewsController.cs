using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Tip_Top.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TipViewsController : ControllerBase
{
    private readonly IViewTipService _service;

    public TipViewsController(IViewTipService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<TipViewDTO>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TipViewDTO>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("tip/{tipId:int}")]
    public async Task<ActionResult<List<TipViewDTO>>> GetByTip(int tipId)
        => Ok(await _service.GetByTipIdAsync(tipId));

    // רושם צפייה. אם הצפייה לא נספרת (אותה שיחה / תורם בטיפ שלו) מוחזר counted=false
    [HttpPost]
    public async Task<IActionResult> Create(CreateTipViewDTO dto)
    {
        var created = await _service.CreateAsync(dto);
        return created == null
            ? Ok(new { counted = false })
            : CreatedAtAction(nameof(GetById), new { id = created.ViewId }, created);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}