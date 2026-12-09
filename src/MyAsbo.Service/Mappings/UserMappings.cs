using MyAsbo.Domain.Entities;
using MyAsbo.Service.DTOs.Users;

namespace MyAsbo.Service.Mappings;

public static class UserMappings
{
    public static UserResultDto ToResultDto(this User user)
    {
        return new UserResultDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            MiddleName = user.MiddleName,
            Login = user.Login,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role,
            IsActive = user.IsActive,
            OrganizationId = user.OrganizationId,
        };
    }

}

