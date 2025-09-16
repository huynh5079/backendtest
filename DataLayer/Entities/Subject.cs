using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class Subject : BaseEntity
{
    // public string SubjectId { get; set; }

    public string? SubjectName { get; set; }

    public virtual ICollection<ClassRequest> ClassRequests { get; set; } = new List<ClassRequest>();

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();
}
