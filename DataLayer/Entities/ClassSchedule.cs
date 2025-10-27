using System;

namespace DataLayer.Entities;

public partial class ClassSchedule : BaseEntity
{
    public string ClassId { get; set; } = null!;

    public string DayOfWeek { get; set; } = null!;

    public string Session { get; set; } = null!;

    public string Slot { get; set; } = null!;

    public string StartTime { get; set; } = null!;

    public string EndTime { get; set; } = null!;

    public virtual Class Class { get; set; } = null!;
}
