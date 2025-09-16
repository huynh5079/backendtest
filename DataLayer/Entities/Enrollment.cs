using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class Enrollment : BaseEntity
{
    // public string EnrollmentId { get; set; }

    public string? ClassId { get; set; }

    public string? StudentId { get; set; }

    public string? TimeSlot { get; set; }

    public string? PaymentStatus { get; set; }

    public DateTime? EnrolledAt { get; set; }

    public virtual Class? Class { get; set; }

    public virtual StudentProfile? Student { get; set; }
}
