using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Core.DTOs;

/// <summary>Data sent by the client to create or update a task.</summary>
public class SaveTaskDto
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Display(Name = "Completed")]
    public bool IsCompleted { get; set; }

    [Display(Name = "Due date")]
    [DataType(DataType.DateTime)]
    public DateTime? DueDate { get; set; }
}
