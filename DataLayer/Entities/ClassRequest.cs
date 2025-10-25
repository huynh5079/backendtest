using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class ClassRequest : BaseEntity
{
    // public string RequestId { get; set; }

    public string? StudentId { get; set; }

    public string? TutorId { get; set; }

    public string? SubjectId { get; set; }

    public string? EducationLevelId { get; set; }

    public string? Description { get; set; }

    public string? Location { get; set; }

    public int? SessionCount { get; set; }

    public string? SpecialRequirements { get; set; }

    public decimal? Budget { get; set; }

    public string? Status { get; set; }

    public string? Mode { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public virtual ICollection<ClassRequestSchedule> ClassRequestSchedules { get; set; } = new List<ClassRequestSchedule>();

    public virtual StudentProfile? Student { get; set; }

    public virtual Subject? Subject { get; set; }

    public virtual EducationLevel? EducationLevel { get; set; }

    public virtual TutorProfile? Tutor { get; set; }
}
