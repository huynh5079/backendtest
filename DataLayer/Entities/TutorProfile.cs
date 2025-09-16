using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class TutorProfile : BaseEntity
{
    // public string TutorId { get; set; }

    public string? UserId { get; set; }

    public string? Bio { get; set; }

    public string? Certificates { get; set; }

    public string? Experience { get; set; }

    public double? Rating { get; set; }

    public bool? ApprovedByAdmin { get; set; }

    public virtual ICollection<ClassRequest> ClassRequests { get; set; } = new List<ClassRequest>();

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual User? User { get; set; }
}
