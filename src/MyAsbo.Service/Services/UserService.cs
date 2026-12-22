using Microsoft.EntityFrameworkCore;
using MyAsbo.Data.IRepositories;
using MyAsbo.Domain.Entities;
using MyAsbo.Domain.Enums;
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

    public async Task DeactivateAsync(long id, long organizationId)
    {
        var user = await GetUserOrThrowAsync (id, organizationId);

        if(user.Role == UserRole.Director)
        {
            throw new CustomException(400, "Direktorni faolsizlantirib bo'lmaydi");
        }

        user.IsActive = false;

        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();
    }

    public async Task ActivateAsync(long id, long organizationId)
    {
        var user = await GetUserOrThrowAsync(id, organizationId);

        user.IsActive = true;

        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();
    }
    public async Task ChangePasswordAsync(long userId, ChangePasswordDto passwordDto)
    {
        var user = await _userRepository.SelectAsync(u => u.Id == userId);
        if(user is null)
        {
            throw new CustomException(404, "Foydalanuvchi topilmadi");
        }

        if(!PasswordHelper.Verify(passwordDto.CurrentPassword, user.PasswordHash))
        {
            throw new CustomException(400, "Joriy parol noto'g'ri");
        }

        if (PasswordHelper.Verify(passwordDto.NewPassword, user.PasswordHash))
        {
            throw new CustomException(400, "Yangi parol joriy paroldan farq qilishi kerak");
        }  

       
        SetPassword(user, passwordDto.NewPassword);
        
        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();
    }

    public async Task ResetPasswordAsync(long id, ResetPasswordDto resetpasswordDto, long organizationId)
    {
        var user = await GetUserOrThrowAsync(id, organizationId);

        if(user.Role == UserRole.Director)
        {
            throw new CustomException(400, "Direktor parolini bu yerda tiklab bo'lmaydi");
        }

      
        SetPassword(user, resetpasswordDto.NewPassword);
        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();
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
        var user = await GetUserOrThrowAsync(id, organizationId);

        return user.ToResultDto();

    }

    public async Task<UserResultDto> UpdateAsync(long id, UserUpdateDto dto, long organizationId)
    {
        var user = await GetUserOrThrowAsync(id, organizationId);

        if(user.Role == UserRole.Director)
        {
            throw new CustomException(400, "Direktor ma'lumotlarini bu yerdan o'zgartirib bo'lmaydi");
        }

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.MiddleName = dto.MiddleName;
        user.PhoneNumber = dto.PhoneNumber;
        user.Role = dto.Role;

        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();

        return user.ToResultDto();
    }

    private async Task<User> GetUserOrThrowAsync(long id, long organizationId)
    {
        var user = await _userRepository
            .SelectAsync(u => u.Id == id && u.OrganizationId == organizationId);

        if(user is null)
        {
            throw new CustomException(404, "Xodim topilmadi");
        }

        return user;
    }

    private static void SetPassword(User user, string newpassword)
    {
        user.PasswordHash = PasswordHelper.Hash(newpassword);
        user.SecurityStamp = Guid.NewGuid().ToString();
    }

    
}


