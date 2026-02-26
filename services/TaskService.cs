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
        public async Task AddTask(TaskItemDto dto)
        {
            try
            {
                dto.TaskId = Guid.NewGuid();
                var Task = _mapper.Map<TaskEntity>(dto);
                await _tasks.InsertOneAsync(Task);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
        public async Task UpdateTask(TaskListDto dto, Guid userId)
        {
            try
            {

                Console.WriteLine("entered the uodatedTasks field");
                var filter = Builders<TaskEntity>.Filter.And(
                        Builders<TaskEntity>.Filter.Eq(t => t.UserId, dto.UserId),
                        Builders<TaskEntity>.Filter.Eq(t => t.TaskId, dto.TaskId)
                    );


                var update = Builders<TaskEntity>.Update.Set(u => u.Task, dto.Task);

                var result = await _tasks.UpdateOneAsync(filter, update);

                if (result.MatchedCount == 0)
                    throw new Exception("User not found");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

        }

        public async Task Complete(TaskItemDto dto)
        {
            try
            {

                Console.WriteLine("entered the uodatedTasks field");
                var filter = Builders<TaskEntity>.Filter.And(
                        Builders<TaskEntity>.Filter.Eq(t => t.UserId, dto.UserId),
                        Builders<TaskEntity>.Filter.Eq(t => t.TaskId, dto.TaskId)
                    );


                var update = Builders<TaskEntity>.Update.Set(u => u.IsCompleted, true);

                var result = await _tasks.UpdateOneAsync(filter, update);

                if (result.MatchedCount == 0)
                    throw new Exception("User not found");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

        }
    }
}
