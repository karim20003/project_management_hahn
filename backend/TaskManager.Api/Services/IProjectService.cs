using TaskManager.Api.Models.DTOs;

namespace TaskManager.Api.Services;

public interface IProjectService
{
    Task<List<ProjectDTO>> GetAllProjectsByUserAsync(long userId);
    Task<ProjectDTO> GetProjectByIdAsync(long id, long userId);
    Task<ProjectDTO> CreateProjectAsync(ProjectDTO dto, long userId);
    Task<ProjectDTO> UpdateProjectAsync(long id, ProjectDTO dto, long userId);
    Task DeleteProjectAsync(long id, long userId);
    Task<ProgressDTO> GetProjectProgressAsync(long id, long userId);
}