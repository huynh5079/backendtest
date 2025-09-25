using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.ClassRequest;

public class CreateClassRequestDto
{
    [Required(ErrorMessage = "StudentId is required")]
    public string StudentId { get; set; } = string.Empty;

    [Required(ErrorMessage = "TutorId is required")]
    public string TutorId { get; set; } = string.Empty;

    [Required(ErrorMessage = "SubjectId is required")]
    public string SubjectId { get; set; } = string.Empty;

    [Required(ErrorMessage = "EducationLevelId is required")]
    public string EducationLevelId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Schedule is required")]
    public string Schedule { get; set; } = string.Empty;

    [Required(ErrorMessage = "Budget is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Budget must be greater than 0")]
    public decimal Budget { get; set; }

    public string? Status { get; set; } = "Pending";

    public string? Mode { get; set; }
}
