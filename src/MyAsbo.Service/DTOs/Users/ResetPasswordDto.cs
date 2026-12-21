using System.ComponentModel.DataAnnotations;

namespace MyAsbo.Service.DTOs.Users;

public class ResetPasswordDto
{
    [Required(ErrorMessage = "Yangi parol kiritilishi shart")]
    [StringLength(72, MinimumLength =8, ErrorMessage = "Parol 8 tadan 72 belgigacha bo'lishi kerak")]
    public string NewPassword { get; set; } = string.Empty;
}

