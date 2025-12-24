using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Models.DTOs;

public class ProjectDTO
{
    public long? Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
    public long? UserId { get; set; }
    public DateTime? CreatedAt { get; set; }
}