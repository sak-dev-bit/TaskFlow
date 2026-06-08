using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using TaskModel = TaskFlow.Api.Models.Task;
using TaskStatus = TaskFlow.Api.Models.TaskStatus;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TaskModel>>> GetTasks()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskModel>> GetTask(string id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return NotFound(new { message = "Task not found." });
            }

            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<TaskModel>> CreateTask([FromBody] TaskModel task)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User ID not found in token." });
            }
            task.AssignedTo = userId;

            var createdTask = await _taskService.CreateTaskAsync(task);
            return CreatedAtAction(nameof(GetTask), new { id = createdTask.Id }, createdTask);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskModel>> UpdateTask(string id, [FromBody] TaskModel task)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingTask = await _taskService.GetTaskByIdAsync(id);
            if (existingTask == null)
            {
                return NotFound(new { message = "Task not found." });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (existingTask.AssignedTo != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            var updatedTask = await _taskService.UpdateTaskAsync(id, task);
            if (updatedTask == null)
            {
                return BadRequest(new { message = "Failed to update task." });
            }

            return Ok(updatedTask);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(string id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return NotFound(new { message = "Task not found." });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (task.AssignedTo != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            var deleted = await _taskService.DeleteTaskAsync(id);
            if (!deleted)
            {
                return BadRequest(new { message = "Failed to delete task." });
            }

            return NoContent();
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TaskModel>> ApproveTask(string id, [FromBody] UpdateStatusRequest request)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return NotFound(new { message = "Task not found." });
            }

            var updatedTask = await _taskService.UpdateTaskStatusAsync(id, request.Status);
            if (updatedTask == null)
            {
                return BadRequest(new { message = "Failed to update task status." });
            }

            return Ok(updatedTask);
        }
    }

    public class UpdateStatusRequest
    {
        public TaskStatus Status { get; set; }
    }
}
