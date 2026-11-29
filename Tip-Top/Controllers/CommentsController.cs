using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Tip_Top.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _service;

    public CommentsController(ICommentService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<CommentDTO>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CommentDTO>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("tip/{tipId:int}")]
    public async Task<ActionResult<List<CommentDTO>>> GetByTip(int tipId)
        => Ok(await _service.GetByTipIdAsync(tipId));

    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<CommentDTO>>> GetByUser(int userId)
        => Ok(await _service.GetByUserIdAsync(userId));

    [HttpPost]
    public async Task<ActionResult<CommentDTO>> Create(CreateCommentDTO dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.CommentId }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CommentDTO>> Update(int id, UpdateCommentDTO dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}