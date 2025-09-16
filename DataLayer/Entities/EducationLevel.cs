using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class EducationLevel : BaseEntity
{
    // public string EducationLevelId { get; set; }

    public string? LevelName { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<StudentProfile> StudentProfiles { get; set; } = new List<StudentProfile>();
    public virtual ICollection<ClassRequest> ClassRequests { get; set; } = new List<ClassRequest>();

}
