using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using models.Entities;
using MongoDB.Driver;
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
        public async Task addTasksToDB([FromBody] List<string> Tasks)
        {
            var abc = _taskService

        }
    }
}
