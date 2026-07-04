using Application.Common;
using Application.DTOs.Video;
using Microsoft.AspNetCore.Http;

namespace Application.Interfaces;

public interface IVideoUploadService
{
    // instructorId/role passed through for the same ownership check
    // LessonService already does — only the course's own Instructor or
    // Admin/SuperAdmin may attach a video file to a lesson.
    Task<Result<VideoUploadResponseDto>> UploadLessonVideoAsync(
        Guid lessonId, IFormFile file, string userId, string role, string baseUrl);

    Task<Result<string>> DeleteLessonVideoAsync(Guid lessonId, string userId, string role);
}
