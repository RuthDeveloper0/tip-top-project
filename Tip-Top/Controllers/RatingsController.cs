using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Tip_Top.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RatingsController : ControllerBase
{
    private readonly IRatingService _service;

    public RatingsController(IRatingService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<RatingDTO>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RatingDTO>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("tip/{tipId:int}")]
    public async Task<ActionResult<List<RatingDTO>>> GetByTip(int tipId)
        => Ok(await _service.GetByTipIdAsync(tipId));

    [HttpPost]
    public async Task<ActionResult<RatingDTO>> Create(CreateRatingDTO dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.RatingId }, created);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}