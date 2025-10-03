using Microsoft.AspNetCore.Mvc;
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
        public ActionResult<UserDetails> UpdatePartial(string id, [FromBody] UserDetails updatedFields)
        {
            var filter = Builders<UserDetails>.Filter.Eq(u => u.id, id);
            var updateDef = Builders<UserDetails>.Update;
            var updates = new List<UpdateDefinition<UserDetails>>();

            if (updatedFields.username != null)
                updates.Add(updateDef.Set(u => u.username, updatedFields.username)); 
            
            if (updatedFields.petName != null)
                updates.Add(updateDef.Set(u => u.petName, updatedFields.petName));

            if (updatedFields.task.Count != 0)
                updates.Add(updateDef.Set(u => u.task, updatedFields.task)); 
            
            if (updatedFields.petNum != 0)
                updates.Add(updateDef.Set(u => u.petNum, updatedFields.petNum));


            if (updates.Count == 0)
                return BadRequest("No fields to update.");

            var update = updateDef.Combine(updates);

            var result = _users.UpdateOne(filter, update);

            if (result.MatchedCount == 0)
                return NotFound();

            var updatedUser = _users.Find(filter).FirstOrDefault();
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
