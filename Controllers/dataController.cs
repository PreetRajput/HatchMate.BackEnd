using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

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
                Console.WriteLine(_users);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Constructor failed: " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult<List<UserDetails>> Get()
        {
            var users = _users.Find(u => true).ToList();
            Console.WriteLine($"Found {users.Count} users");
            return users;
        }

        [HttpPost]
        public ActionResult<UserDetails> Create(UserDetails user)
        {
            _users.InsertOne(user);
            return CreatedAtAction(nameof(Get), new { id = user.id }, user);
        }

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

        [HttpGet("{id}")]
        public ActionResult<UserDetails> GetUser(string id)
        {
            var user = _users.Find(u => u.id == id).FirstOrDefault();
            if (user == null)
                return NotFound();
            return Ok(user);
        }

       


    }

}
