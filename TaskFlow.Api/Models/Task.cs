using System;
using System.Text.Json.Serialization;

namespace TaskFlow.Api.Models
{
    public class Task
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("status")]
        public TaskStatus Status { get; set; } = TaskStatus.Todo;

        [JsonPropertyName("priority")]
        public TaskPriority? Priority { get; set; } = TaskPriority.Medium;

        [JsonPropertyName("dueDate")]
        public DateTime? DueDate { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [JsonPropertyName("updatedAt")]
        public DateTime? UpdatedAt { get; set; }

        [JsonPropertyName("assignedTo")]
        public string? AssignedTo { get; set; }
    }

    public enum TaskStatus
    {
        Todo,
        InProgress,
        Completed,
        Cancelled
    }

    public enum TaskPriority
    {
        Low,
        Medium,
        High,
        Critical
    }
}
