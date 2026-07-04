using Application.Common;
using Application.DTOs.UserDto;

namespace Application.Interfaces;

public interface IUserService
{
    Task<Result<List<UserGetDto>>> GetAllAsync();
    Task<Result<UserGetDto>> GetByIdAsync(string id);
    Task<Result<UserGetDto>> CreateAsync(UserCreateDto dto, string actingUserId, string actingUserRole);
    Task<Result<UserGetDto>> UpdateAsync(string id, UserUpdateDto dto, string actingUserId, string actingUserRole);
    Task<Result<bool>> DeleteAsync(string id, string actingUserId, string actingUserRole);
}