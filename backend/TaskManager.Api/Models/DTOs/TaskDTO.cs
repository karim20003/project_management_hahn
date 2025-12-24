using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Models.DTOs;

public class TaskDTO
{
    public long? Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public bool Completed { get; set; }
    public long? ProjectId { get; set; }
    public DateTime? CreatedAt { get; set; }
}