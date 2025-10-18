using TaskHub.Enums;
using TaskHub.Models;

namespace TaskHub.Repositories
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();
        Task<TaskItem> GetByIdAsync(int id);
        Task<IEnumerable<TaskItem>> GetTasksByUserAsync(int userId);
        Task<IEnumerable<TaskItem>> FilterTasksAsync(int? userId = null, TaskItemStatus? status = null, 
            TaskPriority? priority = null, DateTime? dueDateFrom = null, DateTime? dueDateTo = null);
        Task<IEnumerable<TaskItem>> SortTasksAsync(IEnumerable<TaskItem> tasks, string sortBy);
        Task<TaskItem> CreateAsync(TaskItem task);
        Task<TaskItem> UpdateAsync(int id, TaskItem task);
        Task<TaskItem> UpdateStatusAsync(int id, TaskItemStatus status);
        Task<bool> DeleteAsync(int id);
        Task<bool> TaskExistsAsync(int id);
    }
}