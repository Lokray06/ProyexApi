using System;
using System.Collections.Generic;

namespace ProyexApi.Models;

public partial class Project
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    public Priority Priority { get; set; } = Priority.Medium;
    public Visibility Visibility { get; set; } = Visibility.Public;

    /// <summary>
    /// Individual user who created the project
    /// </summary>
    public int OwnerId { get; set; }

    /// <summary>
    /// The organization or team officially sponsoring/owning the project
    /// </summary>
    public int? OwningGroupId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User Owner { get; set; } = null!;

    public virtual Group? OwningGroup { get; set; }

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();

    public virtual ICollection<UserProject> UserProjects { get; set; } = new List<UserProject>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<ProjectPermission> ProjectPermissions { get; set; } = new List<ProjectPermission>();
}