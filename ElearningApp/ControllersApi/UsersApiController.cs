using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/users")]
public class UsersApiController : ControllerBase
{
    private readonly AuthService _service;

    public UsersApiController(AuthService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var res = await _service.Register(dto);
        return Ok(res);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _service.Login(dto);

        if (user == null) return Unauthorized();

        return Ok(user);
    }
}