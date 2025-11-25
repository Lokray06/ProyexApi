using System;
using System.Collections.Generic;

namespace ProyexApi.Models;

public partial class Group
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public GroupType Type { get; set; } = GroupType.Team;

    /// <summary>
    /// User who created/manages the group
    /// </summary>
    public int OwnerId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User Owner { get; set; } = null!;

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
