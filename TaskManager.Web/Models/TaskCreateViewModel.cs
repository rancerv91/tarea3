using System.ComponentModel.DataAnnotations;

namespace TaskManager.Web.Models;

public class TaskCreateViewModel
{
    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "El título debe tener entre 3 y 200 caracteres")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "La descripción no puede exceder 1000 caracteres")]
    public string? Description { get; set; }
}

public class TaskEditViewModel : TaskCreateViewModel
{
    public int Id { get; set; }
    public bool IsCompleted { get; set; }
}
