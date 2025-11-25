using System;
using System.Collections.Generic;

namespace ProyexApi.Models;

public partial class Task
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int ProjectId { get; set; }

    public TaskStatus Status { get; set; } = TaskStatus.PendingAssignment;
    public Priority Priority { get; set; } = Priority.Medium;

    /// <summary>
    /// Can be NULL if status is pending_assignment
    /// </summary>
    public int? AssignedToUserId { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User? AssignedToUser { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual Project Project { get; set; } = null!;

    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
}
