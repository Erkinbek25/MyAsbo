using MyAsbo.Service.DTOs.Users;

namespace MyAsbo.Service.Interfaces;

public interface IUserService
{
    Task<UserResultDto> CreateAsync(UserCreateDto dto, long organizationId);

}

