using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using models.Dtos;
using models.Entities;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace WebApplication1.services
{
    public class TaskService
    {
        private readonly IMongoCollection<TaskEntity> _tasks;
        private readonly IMapper _mapper;
        public TaskService(MongoDBService mongo, IMapper mapper)
        {
            _tasks = mongo.GetCollection<TaskEntity>("TaskDetails");
            _mapper = mapper;
        }
        public async Task AddTask(TaskListDto dto, Guid userId)
        {
            try
            {
                foreach (var task in dto.Tasks)
                {
                    TaskEntity newTask = new TaskEntity();
                    newTask.UserId = userId;
                    Guid newTaskId = Guid.NewGuid();
                    newTask.Id = newTaskId;
                    newTask.Task = task;
                    await _tasks.InsertOneAsync(newTask);
                    Console.WriteLine("ummm okayyyy");
                }

                    Console.WriteLine("hellloooooo");
            }
            catch (Exception ex)
            {
                Console.WriteLine("addTask error");
                Console.WriteLine(ex.ToString());
            }
        }
        public async Task UpdateTask(TasksIdDto dto, Guid userId)
        {
            try
            {
                foreach(var item in dto.TaskIds)
                {

                    var filter = Builders<TaskEntity>.Filter.And(
                            Builders<TaskEntity>.Filter.Eq(t => t.UserId, userId),
                            Builders<TaskEntity>.Filter.Eq(t => t.Id, item)
                        );
                
                    Console.WriteLine("entered the uodatedTasks field");
                
                    var update = Builders<TaskEntity>.Update.Set(u => u.IsCompleted, true);
                
                    var result = await _tasks.UpdateOneAsync(filter, update);
                
                    if (result.MatchedCount == 0)
                    throw new Exception("User not found");
               
                
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

        }
        public async Task DeleteTask(Guid userId, Guid id)
        {
            var filter = Builders<TaskEntity>.Filter.And(
                Builders<TaskEntity>.Filter.Eq(t => t.UserId, userId),
                Builders<TaskEntity>.Filter.Eq(u => u.Id, id)
                );
            await _tasks.DeleteOneAsync(filter);
        }

        public async Task<List<TaskItemDto>> RetrieveTasks(Guid userId)
        {
            try
            {
                var filter = Builders<TaskEntity>.Filter.Eq(t => t.UserId, userId);
                var response = await _tasks.Find(filter).ToListAsync();
                List<TaskItemDto> taskItem = new List<TaskItemDto>();
                foreach (var entity in response)
                {
                    Console.WriteLine("huh");
                   taskItem.Add(_mapper.Map<TaskItemDto>(entity));
                }
                return taskItem; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not find {userId}");
                Console.WriteLine(ex.ToString());
                return new List<TaskItemDto>(); 
            }
        }
    }
}
