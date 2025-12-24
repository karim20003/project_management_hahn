using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManager.Api.Models.DTOs;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    private long GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return long.Parse(userIdClaim!);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TaskDTO>> UpdateTask(long id, [FromBody] TaskDTO dto)
    {
        var userId = GetUserId();
        var task = await _taskService.UpdateTaskAsync(id, dto, userId);
        return Ok(task);
    }

    [HttpPatch("{id}/complete")]
    public async Task<ActionResult<TaskDTO>> ToggleTaskCompletion(long id)
    {
        var userId = GetUserId();
        var task = await _taskService.ToggleTaskCompletionAsync(id, userId);
        return Ok(task);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(long id)
    {
        var userId = GetUserId();
        await _taskService.DeleteTaskAsync(id, userId);
        return NoContent();
    }
}