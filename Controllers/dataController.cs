using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using models.Dtos;
using models.Entities;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Net.WebSockets;
using System.Security.Claims;
using System.Threading.Tasks;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMongoCollection<UserEntity> _users;
        private readonly IMapper _mapper;
        public UsersController(MongoDBService mongoService, IMapper mapper)
        {
            try
            {
                _users = mongoService.GetCollection<UserEntity>("UserDetails");
                Console.WriteLine("crazyyyyyyyy");
                _mapper = mapper;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Constructor failed: " + ex.Message);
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
        public ActionResult<UserEmailDto> Create(UserEmailDto user)
        {
            var userDto = _mapper.Map<UserEntity>(source: user);
            userDto.Id= Guid.NewGuid();
            _users.InsertOne(userDto);
            return CreatedAtAction(nameof(Get), new { Email = user.Email }, user);
        }

        [Authorize]
        [HttpPatch]
        public async Task<IActionResult> PatchUser(string id, [FromBody] updatedTasks updatedFields)
        {
            var filter = Builders<UserDetails>.Filter.Eq(u => u.id, id);
            var updateDef = Builders<UserDetails>.Update;
            var updates = new List<UpdateDefinition<UserDetails>>();

                // Convert value to BsonValue for MongoDB
                updates.Add(updateDef.Set(u=> u.tasks, updatedFields.tasks));

            var combinedUpdate = updateDef.Combine(updates);
            var result = await _users.UpdateOneAsync(filter, combinedUpdate);

            if (result.MatchedCount == 0)
                return NotFound($"User with id {id} not found.");

            var updatedUser = await _users.Find(filter).FirstOrDefaultAsync();
            return Ok(updatedUser);
        }

        [Authorize]
        [HttpGet("{Id}")] 
        public async Task<UserTasks> GetCurrentUserTasks() // Remove 'id' parameter
        {
            var filter = Builders<UserEntity>.Filter.Eq(u => u.Id, Id);
            var updatedUser = await _users.Find(filter).FirstOrDefaultAsync();

            if (userIdClaim == null)
                return Unauthorized("User identity claim missing.");

            // 2. Query the database using the verified ID from the token
            var filter = Builders<UserDetails>.Filter.Eq(u => u.id, userIdClaim);
            var user = _users.Find(filter).FirstOrDefault();

            if (user == null)
                return NotFound();

            return Ok(user);
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> putDetails(Guid id, [FromBody] UserAppRelatedInfoDto updatedFields)
        {
            // The Id property of UserEntity is of type Guid, so we need to parse the string id to Guid
           

            var filter = Builders<UserEntity>.Filter.Eq(u => u.Id, id);
            var updatedef = Builders<UserEntity>.Update;
            var updates = new List<UpdateDefinition<UserEntity>>();

            if (updatedFields.Username != null)
                updates.Add(updatedef.Set(u => u.Username, updatedFields.Username));
            if (updatedFields.PetName != null)
                updates.Add(updatedef.Set(u => u.PetName, updatedFields.PetName));
            if (updatedFields.PetNum != 0)
                updates.Add(updatedef.Set(u => u.PetNum, updatedFields.PetNum));
            if (updatedFields.Tasks != null && updatedFields.Tasks.Count != 0)
                updates.Add(updatedef.Set(u => u.Tasks, updatedFields.Tasks));

            var combineTasks = updatedef.Combine(updates);

            var result = await _users.UpdateOneAsync(filter, combineTasks);

            if (result.MatchedCount == 0)
            {
                return NotFound("User is not in the list");
            }

            var updatedUser = await _users.Find(filter).FirstOrDefaultAsync();
            return Ok(updatedUser);
        }
       


    }

}

