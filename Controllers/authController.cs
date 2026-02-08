using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using models.Dtos;
using models.Entities;
using MongoDB.Driver;
using System.Threading.Tasks;
using WebApplication1.services;

[ApiController]
[Route("api/[controller]")]
public class authController : ControllerBase
{
    private readonly UserService _userService;
    public authController(UserService userService)
    {
        _userService = userService;
    }

    [HttpPost("github-login")]
    public async Task<IActionResult> GitHubLogin([FromBody] UserEmailDto user)
    {
        UserAuthResponseDto response = await _userService.UpsertAndAuthenticate(user);
        if (response != null)
            return Ok(response);

        return Unauthorized();
    }
}
