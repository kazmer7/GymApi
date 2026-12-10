using System;
using System.Collections.Generic;

namespace gymApi.Models;

public partial class Lesson
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? Trainer { get; set; }

    public int? DurationMinutes { get; set; }

    public int? Level { get; set; }

    public DateTime? RegTime { get; set; }

    public virtual ICollection<Member> Members { get; set; } = new List<Member>();
}
