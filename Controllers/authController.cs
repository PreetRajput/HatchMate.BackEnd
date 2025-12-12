using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using models.Dtos;
using models.Entities;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class authController : ControllerBase
    {
        public readonly UserService _userService;
        authController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("github-login")]
        public async Task<IActionResult> GitHubLogin([FromBody] UserEmailDto user)
        {
            UserAuthResponseDto response = await _userService.UpsertAndAuthenticate(user);
            if (response!= null)
            {
                
                 return Ok(response);
            }
            else
            {
                return Unauthorized();
            }
        }


    }

}
