using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Tip_Top.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<UserDTO>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDTO>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDTO>> Register(RegisterDTO dto)
    {
        var created = await _service.RegisterAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.UserId }, created);
    }

    // יצירה על ידי מנהל (כולל תפקיד)
    [HttpPost]
    public async Task<ActionResult<UserDTO>> Create(CreateUserDTO dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.UserId }, created);
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDTO>> Login(LoginDTO dto)
    {
        var user = await _service.LoginAsync(dto);
        return user == null
            ? Unauthorized(new { message = "שם משתמש או סיסמה שגויים" })
            : Ok(user);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<UserDTO>> Update(int id, UpdateUserDTO dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}