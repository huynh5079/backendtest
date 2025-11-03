using System;

namespace DataLayer.Entities;

public partial class ClassSchedule : BaseEntity
{
    //public string Id { get; set; } = null!;

    public string ClassId { get; set; } = null!;

    public byte DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public virtual Class Class { get; set; } = null!;
}
