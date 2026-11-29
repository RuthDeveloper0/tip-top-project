using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Tip_Top.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _service;

    public SubscriptionsController(ISubscriptionService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<SubscriptionDTO>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SubscriptionDTO>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<SubscriptionDTO>>> GetByUser(int userId)
        => Ok(await _service.GetByUserIdAsync(userId));

    [HttpGet("category/{categoryId:int}")]
    public async Task<ActionResult<List<SubscriptionDTO>>> GetByCategory(int categoryId)
        => Ok(await _service.GetByCategoryIdAsync(categoryId));

    [HttpPost]
    public async Task<ActionResult<SubscriptionDTO>> Create(CreateSubscriptionDTO dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.SubscriptionId }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SubscriptionDTO>> Update(int id, UpdateSubscriptionDTO dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();

    [HttpDelete("user/{userId:int}/category/{categoryId:int}")]
    public async Task<IActionResult> Unsubscribe(int userId, int categoryId)
        => await _service.UnsubscribeAsync(userId, categoryId) ? NoContent() : NotFound();
}