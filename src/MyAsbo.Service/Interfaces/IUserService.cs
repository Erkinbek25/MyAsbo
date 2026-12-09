using MyAsbo.Service.DTOs.Users;

namespace MyAsbo.Service.Interfaces;

public interface IUserService
{
    Task<UserResultDto> CreateAsync(UserCreateDto dto, long organizationId);
    Task<UserResultDto> GetByIdAsync(long id, long organizationId);
    Task<IEnumerable<UserResultDto>> GetAllAsync(long organizationId);

}

