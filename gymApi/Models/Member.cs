using System;
using System.Collections.Generic;

namespace gymApi.Models;

public partial class Member
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string City { get; set; } = null!;

    public int BirthYear { get; set; }

    public DateTime? RegTime { get; set; }

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
