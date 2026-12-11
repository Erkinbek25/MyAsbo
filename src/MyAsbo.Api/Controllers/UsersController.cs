using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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


        return Ok(new {id, login, role, organizationId });
	}

	
	[HttpGet]
	[Authorize(Roles = "Director,HumanResources")]
	public async Task<IActionResult> GetAll()
	{
		var result = await _userService.GetAllAsync(GetOrganizationId());
		return Ok(result);
	}

    [HttpGet("{id:long}")]
    [Authorize(Roles = "Director,HumanResources")]
	public async Task<IActionResult> GetById(long id)
	{
		var result = await _userService.GetByIdAsync(id, GetOrganizationId());
		return Ok(result);
	}

    [HttpPost]
    [Authorize(Roles = "Director")]
    public async Task<IActionResult> Create(UserCreateDto dto)
    {

        var result = await _userService.CreateAsync(dto, GetOrganizationId());
        return Ok(result);
    }

	[HttpPut("{id:long}")]
	[Authorize(Roles = "Director")]
	public async Task<IActionResult> Update(long id, UserUpdateDto dto)
	{
		var result = await _userService.UpdateAsync(id, dto, GetOrganizationId());
		return Ok(result);
	}

	[HttpDelete("{id:long}")]
	[Authorize(Roles = "Director")]
	public async Task<IActionResult> Deactivate(long id)
	{
		await _userService.DeactivateAsync(id, GetOrganizationId());
		return NoContent();
	}

    [HttpPost("{id:long}/activate")]
    [Authorize(Roles = "Director")]
    public async Task<IActionResult> Activate(long id)
    {
        await _userService.ActivateAsync(id, GetOrganizationId());
        return NoContent();
    }

    private long GetOrganizationId()
    {
		var claim = User.FindFirstValue(CustomClaimTypes.OrganizationId);
		if(claim is null)
		{
			throw new CustomException(403, "Siz hech qaysi tashkilotga biriktirilmagansiz");
		}

		return long.Parse(claim);
    }	
}

