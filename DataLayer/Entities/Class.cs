using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class Class : BaseEntity
{
    //public string ClassId { get; set; }

    public string? TutorId { get; set; }

    public string? Title { get; set; }

    public string? SubjectId { get; set; }

    public string? EducationLevelId { get; set; }

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public string? Status { get; set; }

    public int TotalSessions { get; set; }

    public string? TeachingFormat { get; set; }

    public string? Address { get; set; }

    public int StudentLimit { get; set; }

    public int CurrentStudentCount { get; set; }

    public virtual ICollection<ClassAssign> ClassAssigns { get; set; } = new List<ClassAssign>();

    public virtual EducationLevel? EducationLevel { get; set; }

    public virtual ICollection<LearningMaterial> LearningMaterials { get; set; } = new List<LearningMaterial>();

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();

    public virtual ICollection<RecurringSchedule> RecurringSchedules { get; set; } = new List<RecurringSchedule>();

    public virtual ICollection<ClassSchedule> ClassSchedules { get; set; } = new List<ClassSchedule>();

    public virtual Subject? Subject { get; set; }

    public virtual TutorProfile? Tutor { get; set; }
}
