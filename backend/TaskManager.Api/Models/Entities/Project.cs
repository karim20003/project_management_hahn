using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManager.Api.Models.Entities;

[Table("projects")]
public class Project
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Required]
    [Column("user_id")]
    public long UserId { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("UserId")]
    public User User { get; set; } = null!;

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    [NotMapped]
    public long TotalTasks => Tasks?.Count ?? 0;

    [NotMapped]
    public long CompletedTasks => Tasks?.Count(t => t.Completed) ?? 0;

    [NotMapped]
    public double ProgressPercentage => TotalTasks == 0 ? 0 : (double)CompletedTasks / TotalTasks * 100;
}