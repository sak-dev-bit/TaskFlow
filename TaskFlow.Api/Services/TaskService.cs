using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Driver;
using TaskFlow.Api.Data;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly IMongoCollection<Task> _tasks;
        private readonly IMongoClient _mongoClient;

        public TaskService(IMongoClient mongoClient, TaskFlowDbContext dbContext)
        {
            _mongoClient = mongoClient;
            var database = _mongoClient.GetDatabase("TaskFlowDb");
            _tasks = database.GetCollection<Task>("Tasks");
        }

        public async Task<List<Task>> GetAllTasksAsync()
        {
            return await _tasks.Find(task => true).ToListAsync();
        }

        public async Task<Task?> GetTaskByIdAsync(string id)
        {
            return await _tasks.Find(task => task.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Task> CreateTaskAsync(Task task)
        {
            task.Id = Guid.NewGuid().ToString();
            task.CreatedAt = DateTime.UtcNow;
            task.UpdatedAt = DateTime.UtcNow;
            await _tasks.InsertOneAsync(task);
            return task;
        }

        public async Task<Task?> UpdateTaskAsync(string id, Task task)
        {
            task.Id = id;
            task.UpdatedAt = DateTime.UtcNow;
            var result = await _tasks.ReplaceOneAsync(t => t.Id == id, task);
            return result.IsAcknowledged ? task : null;
        }

        public async Task<bool> DeleteTaskAsync(string id)
        {
            var result = await _tasks.DeleteOneAsync(task => task.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }

        public async Task<Task?> UpdateTaskStatusAsync(string id, TaskStatus status)
        {
            var update = Builders<Task>.Update
                .Set(t => t.Status, status)
                .Set(t => t.UpdatedAt, DateTime.UtcNow);
            
            var result = await _tasks.UpdateOneAsync(t => t.Id == id, update);
            
            if (result.IsAcknowledged && result.ModifiedCount > 0)
            {
                return await GetTaskByIdAsync(id);
            }
            
            return null;
        }
    }
}
