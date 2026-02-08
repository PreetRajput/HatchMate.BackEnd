using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using models.Dtos;
using models.Entities;
using MongoDB.Bson;
using MongoDB.Driver;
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
            try
            {
                _users = mongoService.GetCollection<UserEntity>("UserDetails");
                Console.WriteLine("crazyyyyyyyy");
                _mapper = mapper;
                _userService = userService;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Constructor failed: " + ex.Message);
            }

            _userService = userService;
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
        public async Task<IActionResult> Create([FromBody]UserAppRelatedInfoDto dto)
        {
            var userId = Guid.Parse( User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

            var email = User.FindFirst(JwtRegisteredClaimNames.Email)!.Value;


            if (userId == null || email == null)
                return Unauthorized();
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
            var userId = Guid.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

            await _userService.UpdateTasks(userId, dto);

            return NoContent();
        }

        [Authorize]
        [HttpGet("me")] 
        public async Task<IActionResult> GetCurrentUserTasks() // Remove 'id' parameter
        {
            var userId = Guid.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

            var filter = Builders<UserEntity>.Filter.Eq(u => u.Id, userId);
            var userInfo = await _users.Find(filter).FirstOrDefaultAsync();
            if (userInfo == null)
                return NotFound();
            var user= _mapper.Map<UserTasks>(userInfo);


            return Ok(user);
        }
        


    }

}

