using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Models.DTOs;
using TaskManager.Api.Models.Entities;

namespace TaskManager.Api.Services;

public class ProjectService : IProjectService
{
    private readonly ApplicationDbContext _context;

    public ProjectService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProjectDTO>> GetAllProjectsByUserAsync(long userId)
    {
        var projects = await _context.Projects
            .Where(p => p.UserId == userId)
            .Select(p => new ProjectDTO
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                UserId = p.UserId,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        return projects;
    }

    public async Task<ProjectDTO> GetProjectByIdAsync(long id, long userId)
    {
        var project = await _context.Projects
            .Where(p => p.Id == id && p.UserId == userId)
            .Select(p => new ProjectDTO
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                UserId = p.UserId,
                CreatedAt = p.CreatedAt
            })
            .FirstOrDefaultAsync();

        return project ?? throw new KeyNotFoundException("Project not found");
    }

    public async Task<ProjectDTO> CreateProjectAsync(ProjectDTO dto, long userId)
    {
        var project = new Project
        {
            Title = dto.Title,
            Description = dto.Description,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return new ProjectDTO
        {
            Id = project.Id,
            Title = project.Title,
            Description = project.Description,
            UserId = project.UserId,
            CreatedAt = project.CreatedAt
        };
    }

    public async Task<ProjectDTO> UpdateProjectAsync(long id, ProjectDTO dto, long userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (project == null)
            throw new KeyNotFoundException("Project not found");

        project.Title = dto.Title;
        project.Description = dto.Description;

        await _context.SaveChangesAsync();

        return new ProjectDTO
        {
            Id = project.Id,
            Title = project.Title,
            Description = project.Description,
            UserId = project.UserId,
            CreatedAt = project.CreatedAt
        };
    }

    public async Task DeleteProjectAsync(long id, long userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (project == null)
            throw new KeyNotFoundException("Project not found");

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
    }

    public async Task<ProgressDTO> GetProjectProgressAsync(long id, long userId)
    {
        var project = await _context.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (project == null)
            throw new KeyNotFoundException("Project not found");

        return new ProgressDTO
        {
            ProjectId = project.Id,
            ProjectTitle = project.Title,
            TotalTasks = project.TotalTasks,
            CompletedTasks = project.CompletedTasks,
            ProgressPercentage = project.ProgressPercentage
        };
    }
}