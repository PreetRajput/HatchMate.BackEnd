using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class authController : ControllerBase
    {
        private readonly JWTservice _jwt;

        public authController(JWTservice jwt)
        {
            _jwt = jwt;
        }

        [HttpPost("github-login")]
        public IActionResult GitHubLogin([FromBody] string email)
        {
            var token = _jwt.GenerateToken(email);
            // put this where you can inspect the incoming Authorization header
            return Ok(new { token });
        }

    }

}
