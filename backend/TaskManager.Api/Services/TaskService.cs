using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Models.DTOs;
using TaskManager.Api.Models.Entities;

namespace TaskManager.Api.Services;

public class TaskService : ITaskService
{
    private readonly ApplicationDbContext _context;

    public TaskService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskDTO>> GetTasksByProjectAsync(long projectId, long userId)
    {
        // Verify user owns the project
        var projectExists = await _context.Projects
            .AnyAsync(p => p.Id == projectId && p.UserId == userId);

        if (!projectExists)
            throw new KeyNotFoundException("Project not found");

        var tasks = await _context.Tasks
            .Where(t => t.ProjectId == projectId)
            .Select(t => new TaskDTO
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                Completed = t.Completed,
                ProjectId = t.ProjectId,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();

        return tasks;
    }

    public async Task<TaskDTO> CreateTaskAsync(long projectId, TaskDTO dto, long userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId && p.UserId == userId);

        if (project == null)
            throw new KeyNotFoundException("Project not found");

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate.HasValue ? DateTime.SpecifyKind(dto.DueDate.Value, DateTimeKind.Utc) : null,
            Completed = false,
            ProjectId = projectId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return new TaskDTO
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Completed = task.Completed,
            ProjectId = task.ProjectId,
            CreatedAt = task.CreatedAt
        };
    }

    public async Task<TaskDTO> UpdateTaskAsync(long taskId, TaskDTO dto, long userId)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == taskId);

        if (task == null || task.Project.UserId != userId)
            throw new KeyNotFoundException("Task not found");

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.DueDate = dto.DueDate.HasValue ? DateTime.SpecifyKind(dto.DueDate.Value, DateTimeKind.Utc) : null;

        await _context.SaveChangesAsync();

        return new TaskDTO
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Completed = task.Completed,
            ProjectId = task.ProjectId,
            CreatedAt = task.CreatedAt
        };
    }

    public async Task<TaskDTO> ToggleTaskCompletionAsync(long taskId, long userId)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == taskId);

        if (task == null || task.Project.UserId != userId)
            throw new KeyNotFoundException("Task not found");

        task.Completed = !task.Completed;
        await _context.SaveChangesAsync();

        return new TaskDTO
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Completed = task.Completed,
            ProjectId = task.ProjectId,
            CreatedAt = task.CreatedAt
        };
    }

    public async Task DeleteTaskAsync(long taskId, long userId)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == taskId);

        if (task == null || task.Project.UserId != userId)
            throw new KeyNotFoundException("Task not found");

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
    }
}