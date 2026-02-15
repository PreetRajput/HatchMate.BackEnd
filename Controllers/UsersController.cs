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

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMongoCollection<UserEntity> _users;
        private readonly IMapper _mapper;
        private readonly UserService _userService;
        public UsersController(MongoDBService mongoService, IMapper mapper, UserService userService)
        {
            Console.WriteLine("Constructor START");
            try
            {
                _users = mongoService.GetCollection<UserEntity>("UserDetails");
                _mapper = mapper;
                _userService = userService;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Constructor failed: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        [Authorize]
        [HttpGet]
        public ActionResult<List<UserEntity>> Get()
        {
            var users = _users.Find(u => true).ToList();
            Console.WriteLine($"Found {users.Count} users");
            return users;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserAppRelatedInfoDto dto)
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            Console.WriteLine($"UserId from token: {userIdValue}");
            if (userIdValue == null || email == null)
                return Unauthorized();

            var userId = Guid.Parse(userIdValue);
            Console.WriteLine($"guid: {userId}");

            var entity = _mapper.Map<UserEntity>(dto);
            entity.Id = userId;
            entity.Email = email;

            await _users.InsertOneAsync(entity);

            return NoContent();
        }

        [Authorize]
        [HttpPatch]
        public async Task<IActionResult> PatchUser(/*string id*/ [FromBody] UserTasks dto)
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
                return Unauthorized();

            var userId = Guid.Parse(userIdValue);

            await _userService.UpdateTasks(userId, dto);

            return NoContent();
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUserTasks() // Remove 'id' parameter
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
                return Unauthorized();

            var userId = Guid.Parse(userIdValue);
            Console.Write(userId);
            Console.WriteLine("get me is called");
            var filter = Builders<UserEntity>.Filter.Eq(u => u.Id, userId);
            var userInfo = await _users.Find(filter).FirstOrDefaultAsync();
            if (userInfo == null)
            {
                Console.WriteLine("noooooooone");

                return NotFound();

            }
            var user = _mapper.Map<UserTasks>(userInfo);


            return Ok(user);
        }
        [Authorize]
        [HttpGet("pet")]
        public async Task<IActionResult> GetPet()
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if(string.IsNullOrEmpty(userIdValue))
            {
                return Unauthorized();
            }

            var userId = Guid.Parse(userIdValue);
            var Filter = Builders<UserEntity>.Filter.Eq(u => u.Id, userId);
            var userInfo = await _users.Find(Filter).FirstOrDefaultAsync();
            if(userInfo == null)
            {
                return NotFound();
            }

            var pet = _mapper.Map<PetNameDto>(userInfo);
            return Ok(pet);



        }
    }
}

