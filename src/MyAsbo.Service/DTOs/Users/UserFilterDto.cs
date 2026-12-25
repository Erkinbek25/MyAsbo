using System.ComponentModel.DataAnnotations;

namespace MyAsbo.Service.DTOs.Users;

public class UserFilterDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Sahifa raqami 1 dan kichik bo'lmasligi kerak")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "Sahifa hajmi 1 dan 100 gacha bo'lishi kerak")]
    public int PageSize { get; set; } = 20;

    [StringLength(100, ErrorMessage = "Qidiruv matni 100 belgidan oshmashligi kerak")]
    public string? Search { get; set; }

    public bool? IsActive { get; set; }

}

