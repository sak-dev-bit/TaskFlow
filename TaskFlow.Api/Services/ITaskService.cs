using System.Collections.Generic;
using System.Threading.Tasks;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services
{
    public interface ITaskService
    {
        Task<List<Task>> GetAllTasksAsync();
        Task<Task?> GetTaskByIdAsync(string id);
        Task<Task> CreateTaskAsync(Task task);
        Task<Task?> UpdateTaskAsync(string id, Task task);
        Task<bool> DeleteTaskAsync(string id);
        Task<Task?> UpdateTaskStatusAsync(string id, TaskStatus status);
    }
}
