using Microsoft.EntityFrameworkCore;
using TaskHub.Data;
using TaskHub.Enums;
using TaskHub.Models;

namespace TaskHub.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            return await _context.Tasks.Include(t => t.User).ToListAsync();
        }

        public async Task<TaskItem> GetByIdAsync(int id)
        {
            return await _context.Tasks.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByUserAsync(int userId)
        {
            return await _context.Tasks
                .Include(t => t.User)
                .Where(t => t.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> FilterTasksAsync(int? userId = null, TaskItemStatus? status = null,
            TaskPriority? priority = null, DateTime? dueDateFrom = null, DateTime? dueDateTo = null)
        {
            var query = _context.Tasks.Include(t => t.User).AsQueryable();

            if (userId.HasValue)
                query = query.Where(t => t.UserId == userId.Value);

            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            if (priority.HasValue)
                query = query.Where(t => t.Priority == priority.Value);

            if (dueDateFrom.HasValue)
                query = query.Where(t => t.DueDate >= dueDateFrom.Value);

            if (dueDateTo.HasValue)
                query = query.Where(t => t.DueDate <= dueDateTo.Value);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> SortTasksAsync(IEnumerable<TaskItem> tasks, string sortBy)
        {
            return sortBy?.ToLower() switch
            {
                "duedate" => tasks.OrderBy(t => t.DueDate),
                "priority" => tasks.OrderByDescending(t => t.Priority),
                "title" => tasks.OrderBy(t => t.Title),
                _ => tasks
            };
        }

        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            if (task.Status != TaskItemStatus.Pending)
                task.Status = TaskItemStatus.Pending;

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem> UpdateAsync(int id, TaskItem task)
        {
            var existingTask = await GetByIdAsync(id);
            if (existingTask == null)
                return null;

            existingTask.Title = task.Title ?? existingTask.Title;
            existingTask.Description = task.Description ?? existingTask.Description;
            existingTask.Priority = task.Priority != 0 ? task.Priority : existingTask.Priority;
            existingTask.DueDate = task.DueDate != DateTime.MinValue ? task.DueDate : existingTask.DueDate;
            existingTask.UpdatedAt = DateTime.UtcNow;

            _context.Tasks.Update(existingTask);
            await _context.SaveChangesAsync();
            return existingTask;
        }

        public async Task<TaskItem> UpdateStatusAsync(int id, TaskItemStatus newStatus)
        {
            var task = await GetByIdAsync(id);
            if (task == null)
                return null;

            bool isValidTransition = (task.Status == TaskItemStatus.Pending && newStatus == TaskItemStatus.InProgress) ||
                                     (task.Status == TaskItemStatus.InProgress && newStatus == TaskItemStatus.Completed) ||
                                     (task.Status == newStatus);

            if (!isValidTransition)
                throw new InvalidOperationException($"Cannot transition from {task.Status} to {newStatus}");

            task.Status = newStatus;
            task.UpdatedAt = DateTime.UtcNow;

            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await GetByIdAsync(id);
            if (task == null)
                return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TaskExistsAsync(int id)
        {
            return await _context.Tasks.AnyAsync(t => t.Id == id);
        }
    }
}