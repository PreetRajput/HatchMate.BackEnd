using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        private readonly IMongoCollection<UserDetails> _users;

        public UsersController(MongoDBService mongoService)
        {
            try
            {
                _users = mongoService.GetCollection<UserDetails>("UserDetails");
                Console.WriteLine("crazyyyyyyyy");

            }
            catch (Exception ex)
            {
                Console.WriteLine("Constructor failed: " + ex.Message);
            }
        }
        [Authorize]
        [HttpGet]
        public ActionResult<List<UserDetails>> Get()
        {
            var users = _users.Find(u => true).ToList();
            Console.WriteLine($"Found {users.Count} users");
            return users;
        }
        [Authorize]
        [HttpPost]
        public ActionResult<UserDetails> Create(UserDetails user)
        {
            _users.InsertOne(user);
            return CreatedAtAction(nameof(Get), new { id = user.id }, user);
        }
        [Authorize]
        [HttpPatch("{id}")]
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
        [HttpGet("me")] 
        public ActionResult<UserDetails> GetCurrentUser() // Remove 'id' parameter
        {
            // 1. Get the authenticated user's unique ID from the token (the 'sub' or 'id' claim)
            var userIdClaim = User.FindFirst(ClaimTypes.Email)?.Value;

            // Check if the claim exists (should always exist if [Authorize] passed)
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
        public async Task<IActionResult> putDetails(string id, [FromBody] UserDetails updatedFields)
        {
            var filter= Builders<UserDetails>.Filter.Eq(u=> u.id,  id);
            var updatedef= Builders<UserDetails>.Update;
            var updates = new List<UpdateDefinition<UserDetails>>();

            if (updatedFields.username != null)
                updates.Add(updatedef.Set(u => u.username, updatedFields.username));
            if (updatedFields.petName != null)
                updates.Add(updatedef.Set(u => u.petName, updatedFields.petName));
            if (updatedFields.petNum != 0)
                updates.Add(updatedef.Set(u => u.petNum, updatedFields.petNum));
            if (updatedFields.tasks != null && updatedFields.tasks.Count != 0)
                updates.Add(updatedef.Set(u => u.tasks, updatedFields.tasks));


            var combineTasks = updatedef.Combine(updates);

            var result= await _users.UpdateOneAsync(filter, combineTasks);

            if (result.MatchedCount == 0)
            {
                return NotFound("User is not in the list");

            }


            var updatedUser = await _users.Find(filter).FirstOrDefaultAsync();
            return Ok(updatedUser);



        }
       


    }

}

