using Application.Common;
using Application.DTOs.Video;
using Application.Interfaces;
using Application.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Services;

public class VideoUploadService(
    IWebHostEnvironment env,
    ILessonRepository lessonRepository) : IVideoUploadService
{
    private static readonly string[] AllowedExtensions = [".mp4", ".webm", ".mov", ".m4v"];

    // 500 MB per video — a reasonable cap for a self-hosted project where
    // files live on this server's own disk (see the class-level note below).
    // Raise this if your disk has room and your instructors need it, but
    // it's a deliberate choice, not an oversight: this is NOT cloud storage,
    // every uploaded video counts against your server's actual free disk
    // space, and large video files add up fast across many lessons.
    private const long MaxFileSize = 500L * 1024 * 1024;

    private static bool IsAdminTier(string role) => role is "Admin" or "SuperAdmin";

    public async Task<Result<VideoUploadResponseDto>> UploadLessonVideoAsync(
        Guid lessonId, IFormFile file, string userId, string role, string baseUrl)
    {
        if (file.Length == 0)
        {
            return Result<VideoUploadResponseDto>.Fail("Файл не выбран", ErrorType.Validation);
        }

        var ext = Path.GetExtension(file.FileName).ToLower();
        if (!AllowedExtensions.Contains(ext))
        {
            return Result<VideoUploadResponseDto>.Fail("Допустимые форматы: mp4, webm, mov, m4v", ErrorType.Validation);
        }

        if (file.Length > MaxFileSize)
        {
            return Result<VideoUploadResponseDto>.Fail(
                $"Файл не должен превышать {MaxFileSize / 1024 / 1024} МБ", ErrorType.Validation);
        }

        var lesson = await lessonRepository.GetLesson(l => l.Id == lessonId);
        if (lesson is null)
        {
            return Result<VideoUploadResponseDto>.Fail("Урок не найден", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && lesson.Course.InstructorId != userId)
        {
            return Result<VideoUploadResponseDto>.Fail("Access denied", ErrorType.Forbidden);
        }

        DeletePhysicalFile(lesson.VideoFilePath);

        var uploadFolder = Path.Combine(env.WebRootPath, "uploads", "videos");
        if (!Directory.Exists(uploadFolder))
        {
            Directory.CreateDirectory(uploadFolder);
        }

        var fileName = $"lesson_{lessonId}_{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(uploadFolder, fileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var relativePath = $"/uploads/videos/{fileName}";
        lesson.VideoFilePath = relativePath;
        await lessonRepository.UpdateLesson(lesson);

        return Result<VideoUploadResponseDto>.Ok(new VideoUploadResponseDto
        {
            VideoUrl = baseUrl + relativePath,
            FileSizeBytes = file.Length
        });
    }

    public async Task<Result<string>> DeleteLessonVideoAsync(Guid lessonId, string userId, string role)
    {
        var lesson = await lessonRepository.GetLesson(l => l.Id == lessonId);
        if (lesson is null)
        {
            return Result<string>.Fail("Урок не найден", ErrorType.NotFound);
        }

        if (!IsAdminTier(role) && lesson.Course.InstructorId != userId)
        {
            return Result<string>.Fail("Access denied", ErrorType.Forbidden);
        }

        DeletePhysicalFile(lesson.VideoFilePath);
        lesson.VideoFilePath = null;
        await lessonRepository.UpdateLesson(lesson);

        return Result<string>.Ok("Видео удалено");
    }

    private void DeletePhysicalFile(string? relativePath)
    {
        if (string.IsNullOrEmpty(relativePath))
        {
            return;
        }

        var fullPath = Path.Combine(env.WebRootPath, relativePath.TrimStart('/'));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}
