namespace TaskManager.Api.Models.DTOs;

public class ProgressDTO
{
    public long ProjectId { get; set; }
    public string ProjectTitle { get; set; } = string.Empty;
    public long TotalTasks { get; set; }
    public long CompletedTasks { get; set; }
    public double ProgressPercentage { get; set; }
}