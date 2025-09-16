using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class Lesson : BaseEntity
{
    // public string LessonId { get; set; }

    public string? ClassId { get; set; }

    public DateTime? ScheduledTime { get; set; }

    public TimeOnly? Duration { get; set; }

    public string? Status { get; set; }

    public virtual Class? Class { get; set; }

    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

    public virtual ICollection<Media> Media { get; set; } = new List<Media>();

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();
}
