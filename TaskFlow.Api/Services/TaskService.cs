using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskModel = TaskFlow.Api.Models.Task;
using TaskStatus = TaskFlow.Api.Models.TaskStatus;

namespace TaskFlow.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly TaskFlowDbContext _dbContext;

        public TaskService(TaskFlowDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<TaskModel>> GetAllTasksAsync()
        {
            return await _dbContext.Tasks.ToListAsync();
        }

        public async Task<TaskModel?> GetTaskByIdAsync(string id)
        {
            return await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TaskModel> CreateTaskAsync(TaskModel task)
        {
            task.Id = Guid.NewGuid().ToString();
            task.CreatedAt = DateTime.UtcNow;
            task.UpdatedAt = DateTime.UtcNow;
            await _dbContext.Tasks.AddAsync(task);
            await _dbContext.SaveChangesAsync();
            return task;
        }

        public async Task<TaskModel?> UpdateTaskAsync(string id, TaskModel task)
        {
            var existing = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (existing == null) return null;

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.Status = task.Status;
            existing.Priority = task.Priority;
            existing.DueDate = task.DueDate;
            existing.UpdatedAt = DateTime.UtcNow;
            
            await _dbContext.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteTaskAsync(string id)
        {
            var existing = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (existing == null) return false;

            _dbContext.Tasks.Remove(existing);
            var deleted = await _dbContext.SaveChangesAsync();
            return deleted > 0;
        }

        public async Task<TaskModel?> UpdateTaskStatusAsync(string id, TaskStatus status)
        {
            var existing = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (existing == null) return null;

            existing.Status = status;
            existing.UpdatedAt = DateTime.UtcNow;
            
            await _dbContext.SaveChangesAsync();
            return existing;
        }
    }
}
