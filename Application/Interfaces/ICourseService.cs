using Application.Common;
using Application.DTOs.CourseDto;
using Microsoft.AspNetCore.Http;

namespace Application.Interfaces;

public interface ICourseService
{
    Task<Result<PagedResult<GetCourseDto>>> GetAllAsync(CourseFilterDto filter);
    Task<Result<GetCourseDto>> GetByIdAsync(Guid id);
    Task<Result<GetCourseDto>> CreateAsync(string instructorId, CreateCourseDto dto);
    Task<Result<GetCourseDto>> UpdateAsync(Guid id, string instructorId, string role, UpdateCourseDto dto);
    Task<Result<string>> DeleteAsync(Guid id, string userId, string role);
    Task<Result<string>> PublishAsync(Guid id, string instructorId, string role);
    Task<Result<string>> UploadThumbnailAsync(Guid id, string instructorId, string role, IFormFile file, string baseUrl);
}