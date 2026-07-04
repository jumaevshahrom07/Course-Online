using Application.Common;
using Application.DTOs.Avatar;
using Microsoft.AspNetCore.Http;
namespace Application.Interfaces;

public interface IAvatarService
{
    Task<Result<AvatarResponseDto>> UploadAvatarAsync(string userId, IFormFile file, string baseUrl);
    Task<Result<string>> DeleteAvatarAsync(string userId);
}