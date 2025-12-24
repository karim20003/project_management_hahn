using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManager.Api.Models.DTOs;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    private long GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return long.Parse(userIdClaim!);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProjectDTO>>> GetAllProjects()
    {
        var userId = GetUserId();
        var projects = await _projectService.GetAllProjectsByUserAsync(userId);
        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDTO>> GetProjectById(long id)
    {
        var userId = GetUserId();
        var project = await _projectService.GetProjectByIdAsync(id, userId);
        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectDTO>> CreateProject([FromBody] ProjectDTO dto)
    {
        var userId = GetUserId();
        var project = await _projectService.CreateProjectAsync(dto, userId);
        return CreatedAtAction(nameof(GetProjectById), new { id = project.Id }, project);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProjectDTO>> UpdateProject(long id, [FromBody] ProjectDTO dto)
    {
        var userId = GetUserId();
        var project = await _projectService.UpdateProjectAsync(id, dto, userId);
        return Ok(project);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(long id)
    {
        var userId = GetUserId();
        await _projectService.DeleteProjectAsync(id, userId);
        return NoContent();
    }

    [HttpGet("{id}/progress")]
    public async Task<ActionResult<ProgressDTO>> GetProjectProgress(long id)
    {
        var userId = GetUserId();
        var progress = await _projectService.GetProjectProgressAsync(id, userId);
        return Ok(progress);
    }

    [HttpGet("{projectId}/tasks")]
    public async Task<ActionResult<List<TaskDTO>>> GetTasks(long projectId, [FromServices] ITaskService taskService)
    {
        var userId = GetUserId();
        var tasks = await taskService.GetTasksByProjectAsync(projectId, userId);
        return Ok(tasks);
    }

    [HttpPost("{projectId}/tasks")]
    public async Task<ActionResult<TaskDTO>> CreateTask(long projectId, [FromBody] TaskDTO dto, [FromServices] ITaskService taskService)
    {
        var userId = GetUserId();
        var task = await taskService.CreateTaskAsync(projectId, dto, userId);
        return CreatedAtAction(nameof(GetTasks), new { projectId }, task);
    }
}