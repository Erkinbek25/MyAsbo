using Microsoft.EntityFrameworkCore;
using MyAsbo.Data.IRepositories;
using MyAsbo.Domain.Entities;
using MyAsbo.Service.DTOs.Users;
using MyAsbo.Service.Exceptions;
using MyAsbo.Service.Helpers;
using MyAsbo.Service.Interfaces;
using MyAsbo.Service.Mappings;

namespace MyAsbo.Service.Services;

public class UserService : IUserService
{
    private readonly IRepository<User> _userRepository;

    public UserService(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResultDto> CreateAsync(UserCreateDto dto, long organizationId)
    {
        var loginExists = await _userRepository.AnyAsync(u => u.Login == dto.Login);
        if(loginExists)
        {
            throw new CustomException(409, "Bu login band");
        }

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            MiddleName = dto.MiddleName,
            Login = dto.Login,
            PhoneNumber = dto.PhoneNumber,
            PasswordHash = PasswordHelper.Hash(dto.Password),
            Role = dto.Role,
            OrganizationId = organizationId
        };

        await _userRepository.InsertAsync(user);
        await _userRepository.SaveChangesAsync();

        return user.ToResultDto();


    }

    public async Task<IEnumerable<UserResultDto>> GetAllAsync(long organizationId)
    {
        var users = await _userRepository
            .SelectAll(u => u.OrganizationId == organizationId)
            .OrderBy(u => u.Id)
            .ToListAsync();
        
        return users.Select(u => u.ToResultDto());
                    
    }

    public async Task<UserResultDto> GetByIdAsync(long id, long organizationId)
    {
        var user = await _userRepository
            .SelectAsync(u => u.Id == id && u.OrganizationId == organizationId);

        if(user is null)
        {
            throw new CustomException(404, "Xodim topilmadi");
        }
            
        return user.ToResultDto();
    }
}


