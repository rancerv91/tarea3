using System.ComponentModel.DataAnnotations;

namespace TaskManager.Web.Models;

public class TaskItem
{
    public int Id { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }
}
