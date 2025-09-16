using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class Media : BaseEntity
{
    // public string MediaId { get; set; }

    public string? LessonId { get; set; }

    public string? FileUrl { get; set; }

    public string? MediaType { get; set; }

    public string? Transcript { get; set; }

    public string? Summary { get; set; }

    public double? QualityScore { get; set; }

    public virtual Lesson? Lesson { get; set; }
}
