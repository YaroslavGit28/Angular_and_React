using JwtAuthApi.Models;
using JwtAuthApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly JwtService _jwt;

    public AuthController(IUserService userService, JwtService jwt)
    {
        _userService = userService;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!_userService.Register(request))
            return BadRequest("User exists");

        return Ok();
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var user = _userService.Authenticate(request);

        if (user == null)
            return Unauthorized();

        return Ok(new
        {
            token = _jwt.GenerateToken(user.Email)
        });
    }
}