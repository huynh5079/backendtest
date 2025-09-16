using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class StudentProfile : BaseEntity
{
    // public string StudentId { get; set; }

    public string? UserId { get; set; }

    public string? EducationLevelId { get; set; }

    public string? PreferredSubjects { get; set; }

    public virtual ICollection<ClassRequest> ClassRequests { get; set; } = new List<ClassRequest>();

    public virtual EducationLevel? EducationLevel { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<ParentProfile> ParentProfiles { get; set; } = new List<ParentProfile>();

    public virtual User? User { get; set; }
}
