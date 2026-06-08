using System.Collections.Generic;
using System.Threading.Tasks;
using TaskFlow.Api.Models;
using TaskModel = TaskFlow.Api.Models.Task;
using TaskStatus = TaskFlow.Api.Models.TaskStatus;

namespace TaskFlow.Api.Services
{
    public interface ITaskService
    {
        Task<List<TaskModel>> GetAllTasksAsync();
        Task<TaskModel?> GetTaskByIdAsync(string id);
        Task<TaskModel> CreateTaskAsync(TaskModel task);
        Task<TaskModel?> UpdateTaskAsync(string id, TaskModel task);
        Task<bool> DeleteTaskAsync(string id);
        Task<TaskModel?> UpdateTaskStatusAsync(string id, TaskStatus status);
    }
}
