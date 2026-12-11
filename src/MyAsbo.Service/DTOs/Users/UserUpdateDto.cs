using MyAsbo.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MyAsbo.Service.DTOs.Users;

public class UserUpdateDto
{
    [Required(ErrorMessage = "Ism kiritilishi shart")]
    [StringLength(100, ErrorMessage = "Ism 100 belgidan oshmasligi kerak")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Familiya kiritilishi shart")]
    [StringLength(100, ErrorMessage = "Familiya 100 belgidan oshmasligi kerak")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Sharif 100 belgidan oshmasligi kerak")]
    public string? MiddleName { get; set; }

    [StringLength(20, ErrorMessage = "Telefon raqam 20 belgidan oshmasligi kerak")]
    public string? PhoneNumber { get; set; }

    [Range((int)UserRole.Accountant, (int)UserRole.HumanResources, 
        ErrorMessage = "Rol faqat Buxgalter yoki kadr bo'lishi mumkin")]
    public UserRole Role { get; set; }

}

