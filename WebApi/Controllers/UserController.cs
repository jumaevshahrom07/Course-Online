using System.Security.Claims;
using Application.DTOs.UserDto;
using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace WebApi.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Policy = "ManageUsers")]
public class UsersController(IUserService userService) : BaseController
{
    private string ActingUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string ActingUserRole => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await userService.GetAllAsync();
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }        
        return Ok(result.Data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await userService.GetByIdAsync(id);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
    {
        var result = await userService.CreateAsync(dto, ActingUserId, ActingUserRole);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UserUpdateDto dto)
    {
        var result = await userService.UpdateAsync(id, dto, ActingUserId, ActingUserRole);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await userService.DeleteAsync(id, ActingUserId, ActingUserRole);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }
}