using MyAsbo.Service.DTOs.Users;

namespace MyAsbo.Service.Interfaces;

public interface IUserService
{
    Task<UserResultDto> CreateAsync(UserCreateDto dto, long organizationId);
    Task<UserResultDto> GetByIdAsync(long id, long organizationId);
    Task<IEnumerable<UserResultDto>> GetAllAsync(long organizationId);
    Task<UserResultDto> UpdateAsync(long id, UserUpdateDto dto, long organizationId);
    Task DeactivateAsync(long id, long organizationId);
    Task ActivateAsync(long id, long organizationId);
    Task ChangePasswordAsync(long id, ChangePasswordDto passwordDto);
    Task ResetPasswordAsync(long id, ResetPasswordDto resetpasswordDto, long organizarionId );

}

