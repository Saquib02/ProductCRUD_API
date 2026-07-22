using Microsoft.AspNetCore.Mvc;
using ProductCRUD_API.Infrastructure.Identity;

namespace ProductCRUD_API.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly JwtTokenService _jwt;

        public AuthController(JwtTokenService jwt)
        {
            _jwt = jwt;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Dummy validation (for test)
            if (request.Username == "admin" && request.Password == "123")
            {
                var token = _jwt.GenerateToken(request.Username);
                return Ok(new { token });
            }

            return Unauthorized();
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
