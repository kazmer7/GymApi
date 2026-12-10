using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace gymApi.Models;

public partial class Lesson
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? Trainer { get; set; }

    public int? DurationMinutes { get; set; }

    public int? Level { get; set; }

    public DateTime? RegTime { get; set; }

    [JsonIgnore]
    public virtual ICollection<Member> Members { get; set; } = new List<Member>();
}
