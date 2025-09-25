using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.ClassRequest;

public class UpdateClassRequestDto
{
    public string Id { get; set; } = string.Empty;

    public string? StudentId { get; set; }

    public string? TutorId { get; set; }

    public string? SubjectId { get; set; }

    public string? EducationLevelId { get; set; }

    public string? Schedule { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Budget must be greater than 0")]
    public decimal? Budget { get; set; }

    public string? Status { get; set; }

    public string? Mode { get; set; }
}
