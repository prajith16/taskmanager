using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Models;

public class TaskItem
{
    [Key]
    public int TaskId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Task { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public bool IsComplete { get; set; } = false;

    public DateTime? CompletedDateTime { get; set; }
}
