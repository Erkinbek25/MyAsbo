using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyAsbo.Api.Controllers;
using MyAsbo.Service.Constants;
using MyAsbo.Service.DTOs.Users;
using MyAsbo.Service.Exceptions;
using MyAsbo.Service.Interfaces;
using System.Security.Claims;

namespace MyAsbo.Api.Controllers;

[Route("api/Users")]
[ApiController]
[Authorize]
public class UsersController : ControllerBase
{
	private readonly IUserService _userService;
	public UsersController(IUserService userService)
	{
		_userService = userService;
	}

    [HttpGet("me")]
	public IActionResult GetMe()
	{
		var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
		var login = User.FindFirstValue(ClaimTypes.Name);
		var role = User.FindFirstValue(ClaimTypes.Role);
		var organizationId = User.FindFirstValue(CustomClaimTypes.OrganizationId);


        return Ok(new {id, login, role });
	}

	[HttpGet("admin-test")]
	[Authorize(Roles = "Admin")]
	public IActionResult AdminTest()
	{
		return Ok(new { message = "siz Adminsiz, xush kelibsiz!"});
	}

	[HttpPost]
	[Authorize(Roles = "Director")]
	public async Task<IActionResult> Create(UserCreateDto dto)
	{
		var organizationIdClaim = User.FindFirstValue(CustomClaimTypes.OrganizationId);
		if(organizationIdClaim is null)
		{
			throw new CustomException(403, "Siz hech qaysi tashkilotga biriktirilmagansiz");
		}

		var organizatonId = long.Parse(organizationIdClaim);

		var result = await _userService.CreateAsync(dto, organizatonId);
		return Ok(result);
	}
}

