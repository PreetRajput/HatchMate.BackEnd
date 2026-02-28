using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using models.Dtos;
using models.Entities;
using MongoDB.Driver;
using System.Security.Claims;
using WebApplication1.services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        public readonly TaskService _taskService;
        public readonly IMongoCollection<TaskEntity> _tasks;
        public TaskController(TaskService TaskService, MongoDBService mongodbService)
        {
            _taskService = TaskService;
            _tasks = mongodbService.GetCollection<TaskEntity>("TaskDetails");
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddTasksToDB([FromBody] TaskListDto dto)
        {
            try
            {
                foreach(var item in dto.Tasks)
                {
                    Console.WriteLine("task is:", item);
                }
                Console.WriteLine("Entered the addTaskDB api");
                var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userId = Guid.Parse(userIdValue);

                await _taskService.AddTask(dto, userId);
                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return NoContent();
            }

        }
        [HttpGet]
        [Authorize]
        public async Task<List<TaskItemDto>> GetTasksFromDB()
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userId = Guid.Parse(userIdValue);

            var res = await _taskService.RetrieveTasks(userId);
            return res;
        }
        [HttpDelete("{id}")]
        [Authorize]
        public async Task DeleteTaskFromDB(Guid id)
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userId = Guid.Parse(userIdValue);

            await _taskService.DeleteTask(userId, id);
        }
        [HttpPatch]
        [Authorize]
        public async Task markTaskAsCompleted([FromBody] TasksIdDto dto)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userId = Guid.Parse(userIdValue);
            await _taskService.UpdateTask(dto, userId);
        }
     }
}
