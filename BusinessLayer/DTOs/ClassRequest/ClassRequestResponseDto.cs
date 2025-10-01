namespace BusinessLayer.DTOs.ClassRequest;

public class ClassRequestResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Mode { get; set; } = string.Empty;
    public DateTime? ExpiryDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    public string? StudentName { get; set; }
    public string? TutorName { get; set; }
    public string? SubjectName { get; set; }
    public string? EducationLevelName { get; set; }
}
