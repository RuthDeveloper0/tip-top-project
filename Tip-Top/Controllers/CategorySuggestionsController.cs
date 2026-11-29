using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Tip_Top.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategorySuggestionsController : ControllerBase
{
    private readonly ISuggestionCategoryService _service;

    public CategorySuggestionsController(ISuggestionCategoryService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<CategorySuggestionDTO>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategorySuggestionDTO>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<List<CategorySuggestionDTO>>> GetByStatus(string status)
        => Ok(await _service.GetByStatusAsync(status));

    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<CategorySuggestionDTO>>> GetByUser(int userId)
        => Ok(await _service.GetByUserIdAsync(userId));

    [HttpPost]
    public async Task<ActionResult<CategorySuggestionDTO>> Create(CreateCategorySuggestionDTO dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.SuggestionId }, created);
    }

    // החלטת מנהל
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategorySuggestionDTO>> Update(int id, UpdateCategorySuggestionDTO dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}