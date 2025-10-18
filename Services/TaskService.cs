using AutoMapper;
using TaskHub.DTOs;
using TaskHub.Enums;
using TaskHub.Models;
using TaskHub.Repositories;

namespace TaskHub.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public TaskService(ITaskRepository taskRepository, IUserRepository userRepository, IMapper mapper)
        {
            _taskRepository = taskRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TaskItemDto>> GetAllTasksAsync()
        {
            var tasks = await _taskRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<TaskItemDto>>(tasks);
        }

        public async Task<TaskItemDto> GetTaskByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Task ID must be greater than 0");

            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
                throw new KeyNotFoundException($"Task with ID {id} not found");

            return _mapper.Map<TaskItemDto>(task);
        }

        public async Task<IEnumerable<TaskItemDto>> GetTasksByUserAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("User ID must be greater than 0");

            if (!await _userRepository.UserExistsAsync(userId))
                throw new KeyNotFoundException($"User with ID {userId} not found");

            var tasks = await _taskRepository.GetTasksByUserAsync(userId);
            return _mapper.Map<IEnumerable<TaskItemDto>>(tasks);
        }

        public async Task<IEnumerable<TaskItemDto>> FilterAndSortTasksAsync(int? userId = null, TaskItemStatus? status = null,
            TaskPriority? priority = null, DateTime? dueDateFrom = null, DateTime? dueDateTo = null, string sortBy = null)
        {
            if (userId.HasValue && !await _userRepository.UserExistsAsync(userId.Value))
                throw new KeyNotFoundException($"User with ID {userId} not found");

            var tasks = await _taskRepository.FilterTasksAsync(userId, status, priority, dueDateFrom, dueDateTo);
            var sortedTasks = await _taskRepository.SortTasksAsync(tasks, sortBy);
            return _mapper.Map<IEnumerable<TaskItemDto>>(sortedTasks);
        }

        public async Task<TaskItemDto> CreateTaskAsync(CreateTaskItemDto createTaskDto)
        {
            if (!await _userRepository.UserExistsAsync(createTaskDto.UserId))
                throw new KeyNotFoundException($"User with ID {createTaskDto.UserId} not found");

            if (createTaskDto.DueDate <= DateTime.UtcNow)
                throw new InvalidOperationException("Due date must be in the future");

            var task = _mapper.Map<TaskItem>(createTaskDto);
            task.Status = TaskItemStatus.Pending;
            var createdTask = await _taskRepository.CreateAsync(task);
            return _mapper.Map<TaskItemDto>(createdTask);
        }

        public async Task<TaskItemDto> UpdateTaskAsync(int id, UpdateTaskItemDto updateTaskDto)
        {
            if (id <= 0)
                throw new ArgumentException("Task ID must be greater than 0");

            if (!await _taskRepository.TaskExistsAsync(id))
                throw new KeyNotFoundException($"Task with ID {id} not found");

            if (updateTaskDto.DueDate.HasValue && updateTaskDto.DueDate.Value <= DateTime.UtcNow)
                throw new InvalidOperationException("Due date must be in the future");

            var task = _mapper.Map<TaskItem>(updateTaskDto);
            var updatedTask = await _taskRepository.UpdateAsync(id, task);
            return _mapper.Map<TaskItemDto>(updatedTask);
        }

        public async Task<TaskItemDto> UpdateTaskStatusAsync(int id, TaskItemStatus status)
        {
            if (id <= 0)
                throw new ArgumentException("Task ID must be greater than 0");

            if (!await _taskRepository.TaskExistsAsync(id))
                throw new KeyNotFoundException($"Task with ID {id} not found");

            var updatedTask = await _taskRepository.UpdateStatusAsync(id, status);
            return _mapper.Map<TaskItemDto>(updatedTask);
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Task ID must be greater than 0");

            return await _taskRepository.DeleteAsync(id);
        }
    }
}