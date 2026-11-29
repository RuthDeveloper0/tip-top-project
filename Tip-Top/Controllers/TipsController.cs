using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Tip_Top.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TipsController : ControllerBase
{
    private readonly ITipService _service;

    public TipsController(ITipService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<TipDTO>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TipDTO>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("category/{categoryId:int}")]
    public async Task<ActionResult<List<TipDTO>>> GetByCategory(int categoryId)
        => Ok(await _service.GetByCategoryIdAsync(categoryId));

    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<TipDTO>>> GetByUser(int userId)
        => Ok(await _service.GetByUserIdAsync(userId));

    [HttpGet("search")]
    public async Task<ActionResult<List<TipDTO>>> Search([FromQuery] string text)
        => Ok(await _service.SearchByTitleAsync(text));

    [HttpGet("top-rated")]
    public async Task<ActionResult<List<TipDTO>>> TopRated([FromQuery] int count = 10)
        => Ok(await _service.GetTopRatedAsync(count));

    [HttpGet("most-viewed")]
    public async Task<ActionResult<List<TipDTO>>> MostViewed([FromQuery] int count = 10)
        => Ok(await _service.GetMostViewedAsync(count));

    [HttpPost]
    public async Task<ActionResult<TipDTO>> Create(CreateTipDTO dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.TipId }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TipDTO>> Update(int id, UpdateTipDTO dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}