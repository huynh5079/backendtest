using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.ClassRequest;

public class CreateClassRequestDto
{
    [Required(ErrorMessage = "StudentId is required")]
    public string StudentId { get; set; } = string.Empty;

    public string? TutorId { get; set; }

    [Required(ErrorMessage = "SubjectId is required")]
    public string SubjectId { get; set; } = string.Empty;

    [Required(ErrorMessage = "EducationLevelId is required")]
    public string EducationLevelId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location is required")]
    [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters")]
    public string Location { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "SessionCount must be between 1 and 100")]
    public int? SessionCount { get; set; }

    [StringLength(500, ErrorMessage = "SpecialRequirements cannot exceed 500 characters")]
    public string? SpecialRequirements { get; set; }

    [Required(ErrorMessage = "Budget is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Budget must be greater than 0")]
    public decimal Budget { get; set; }

    public string? Status { get; set; } = "Pending";

    public string? Mode { get; set; }
}
