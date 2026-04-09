using Microsoft.AspNetCore.Mvc;

namespace ApiCrud.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] Login model)
        {
            if (model.Username == "admin" && model.Password == "1234")
            {
                return Ok(new { token = "fake-jwt-token" });
            }

            return Unauthorized();
        }
    }

    public class Login
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
