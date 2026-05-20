namespace Products.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using Products.Api.Authentication;
using Products.Infrastructure.Services;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;

    public AuthController(ITokenService tokenService, IConfiguration configuration)
    {
        _tokenService = tokenService;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        var adminEmail = _configuration["ADMIN_EMAIL"] ?? "admin@products.com";
        var adminPassword = _configuration["ADMIN_PASSWORD"] ?? "Admin123!";

        if (request.Email == adminEmail && request.Password == adminPassword)
        {
            var token = _tokenService.GenerateToken("1", request.Email, ["Admin"]);
            return Ok(new LoginResponse(token, DateTime.UtcNow.AddHours(24)));
        }

        return Unauthorized(new { error = "Invalid credentials" });
    }
}
