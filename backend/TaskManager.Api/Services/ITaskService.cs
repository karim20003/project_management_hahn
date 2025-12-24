using TaskManager.Api.Models.DTOs;

namespace TaskManager.Api.Services;

public interface ITaskService
{
    Task<List<TaskDTO>> GetTasksByProjectAsync(long projectId, long userId);
    Task<TaskDTO> CreateTaskAsync(long projectId, TaskDTO dto, long userId);
    Task<TaskDTO> UpdateTaskAsync(long taskId, TaskDTO dto, long userId);
    Task<TaskDTO> ToggleTaskCompletionAsync(long taskId, long userId);
    Task DeleteTaskAsync(long taskId, long userId);
}