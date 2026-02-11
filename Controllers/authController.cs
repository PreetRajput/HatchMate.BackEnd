using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using models.Dtos;
using models.Entities;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Net.WebSockets;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApplication1.services;

[ApiController]
[Route("api/[controller]")]
public class authController : ControllerBase
{
    private readonly IMongoCollection<UserEntity> _users;
    private readonly IMapper _mapper;
    private readonly UserService _userService;
    public authController(MongoDBService mongoService, IMapper mapper, UserService userService)
    {
        Console.WriteLine("Constructor START");
        try
        {
            _users = mongoService.GetCollection<UserEntity>("UserDetails");
            Console.WriteLine("Got collection");
            _mapper = mapper;
            Console.WriteLine("Got mapper");
            _userService = userService;
            Console.WriteLine("Got userService");
            Console.WriteLine("Constructor SUCCESS");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Constructor failed: " + ex.Message);
            Console.WriteLine(ex.StackTrace);
            throw;
        }
    }

    [HttpPost("github-login")]
    public async Task<IActionResult> GitHubLogin([FromBody] UserEmailDto user)
    {
        Console.WriteLine("githubLogin controller");

        UserAuthResponseDto response = await _userService.UpsertAndAuthenticate(user);
        if (response != null)
            return Ok(response);

        return Unauthorized();
    }

  

}
