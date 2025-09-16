using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class ClassSchedule : BaseEntity
{
    // public string ScheduleId { get; set; }

    public string? ClassId { get; set; }

    public DateTime? LessonDate { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string? DayOfWeek { get; set; }

    public string? TimeSlot { get; set; }

    public virtual Class? Class { get; set; }
}
