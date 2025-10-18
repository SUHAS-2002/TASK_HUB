using TaskHub.DTOs;
using TaskHub.Enums;

namespace TaskHub.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItemDto>> GetAllTasksAsync();
        Task<TaskItemDto> GetTaskByIdAsync(int id);
        Task<IEnumerable<TaskItemDto>> GetTasksByUserAsync(int userId);
        Task<IEnumerable<TaskItemDto>> FilterAndSortTasksAsync(int? userId = null, TaskItemStatus? status = null,
            TaskPriority? priority = null, DateTime? dueDateFrom = null, DateTime? dueDateTo = null, string sortBy = null);
        Task<TaskItemDto> CreateTaskAsync(CreateTaskItemDto createTaskDto);
        Task<TaskItemDto> UpdateTaskAsync(int id, UpdateTaskItemDto updateTaskDto);
        Task<TaskItemDto> UpdateTaskStatusAsync(int id, TaskItemStatus status);
        Task<bool> DeleteTaskAsync(int id);
    }
}