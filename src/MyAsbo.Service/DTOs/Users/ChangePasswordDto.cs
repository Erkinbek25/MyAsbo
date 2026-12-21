using System.ComponentModel.DataAnnotations;

namespace MyAsbo.Service.DTOs.Users;

public class ChangePasswordDto
{
    [Required(ErrorMessage = "Joriy parol kiritilishi shart")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yangi parol kiritilishi shart")]
    [StringLength(72, MinimumLength = 8, ErrorMessage = "Parol 8 tadan 72 belgigacha bo'lishi kerak")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yangi parolni takrorlang")]
    [Compare(nameof(NewPassword), ErrorMessage = "Yangi parol bilan bir-biriga mos kelmadi")]
    public string ConfirmationNewPassword { get; set; } = string.Empty;
}



