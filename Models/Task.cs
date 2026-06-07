using System.ComponentModel.DataAnnotations;

namespace AspNetMvcApp.Models;

/// <summary>
/// Represents a task/todo item in the application
/// </summary>
public class Task
{
    /// <summary>
    /// Unique identifier for the task
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Title of the task (required field, max 200 characters)
    /// </summary>
    [Required]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the task (optional, max 2000 characters)
    /// </summary>
    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string? Description { get; set; }

    /// <summary>
    /// Current status of the task (Pending, In Progress, Completed)
    /// </summary>
    [Required]
    public TaskStatus Status { get; set; } = TaskStatus.Pending;

    /// <summary>
    /// Priority level of the task
    /// </summary>
    [Required]
    public Priority Priority { get; set; } = Priority.Medium;

    /// <summary>
    /// Due date for the task
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Date and time when the task was created
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Date and time when the task was last updated
    /// </summary>
    public DateTime LastUpdatedDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Indicates if the task is deleted (soft delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;
}

/// <summary>
/// Enumeration for task status
/// </summary>
public enum TaskStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2,
    OnHold = 3
}

/// <summary>
/// Enumeration for task priority
/// </summary>
public enum Priority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}
