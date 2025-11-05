using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.ClassRequest;

public class UpdateStatusDto
{
    [StringLength(200, ErrorMessage = "Hình thức học (Online/Ofline) là bắt buộc")]
    public string Status { get; set; } = string.Empty;
}
