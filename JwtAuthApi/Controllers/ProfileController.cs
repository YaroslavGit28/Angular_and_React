using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthApi.Controllers;

[ApiController]
[Route("api/profile")]
public class ProfileController : ControllerBase
{
    [Authorize]
    [HttpGet]
    public IActionResult Get()
    {
        var email = User.FindFirst("email")?.Value;

        return Ok(new
        {
            Email = email
        });
    }
}