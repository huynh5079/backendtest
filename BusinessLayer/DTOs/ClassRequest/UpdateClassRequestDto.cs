using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.ClassRequest;

public class UpdateClassRequestDto
{
    public string Id { get; set; } = string.Empty;

    public string? StudentId { get; set; }

    public string? TutorId { get; set; }

    public string? SubjectId { get; set; }

    public string? EducationLevelId { get; set; }

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters")]
    public string? Location { get; set; }

    [Range(1, 100, ErrorMessage = "SessionCount must be between 1 and 100")]
    public int? SessionCount { get; set; }

    [StringLength(500, ErrorMessage = "SpecialRequirements cannot exceed 500 characters")]
    public string? SpecialRequirements { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Budget must be greater than 0")]
    public decimal? Budget { get; set; }

    public string? Status { get; set; }

    public string? Mode { get; set; }
}
