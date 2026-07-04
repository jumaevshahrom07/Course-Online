using Application.Common;
using Application.DTOs.LessonDto;
using Application.Interfaces;
using Application.Repositories;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Services;

public class LessonService(
    ILessonRepository lessonRepository,
    ICourseRepository courseRepository,
    IEnrollmentRepository enrollmentRepository,
    ILessonProgressRepository lessonProgressRepository) : ILessonService
{
    public async Task<Result<List<GetLessonDto>>> GetAllAsync(Guid courseId, string userId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<List<GetLessonDto>>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && role != "Instructor")
        {
            var enrollment = await enrollmentRepository.GetEnrollment(
                e => e.CourseId == courseId &&
                e.StudentId == userId &&
                e.Status == EnrollmentStatus.Active);

            if (enrollment is null)
            {
                return Result<List<GetLessonDto>>.Fail("You are not enrolled in this course", ErrorType.Forbidden);
            }
        }

        var query = await lessonRepository.GetAll();
        var lessons = query
            .Where(l => l.CourseId == courseId)
            .OrderBy(l => l.Order)
            .Select(l => new GetLessonDto
            {
                Id = l.Id,
                Title = l.Title,
                Content = l.Content,
                Order = l.Order,
                DurationMinutes = l.DurationMinutes,
                CreatedAt = l.CreatedAt,
                CourseId = l.CourseId,
                VideoUrl = l.VideoUrl,
                VideoFilePath = l.VideoFilePath
            })
            .ToList();

        if (role != "Admin" && role != "SuperAdmin" && role != "Instructor" && lessons.Count > 0)
        {
            var progressRecords = await lessonProgressRepository.GetProgressForLessons(
                userId, lessons.Select(l => l.Id));

            foreach (var lesson in lessons)
            {
                var progress = progressRecords.FirstOrDefault(p => p.LessonId == lesson.Id);
                if (progress is null)
                {
                    continue;
                }

                lesson.IsCompleted = progress.IsCompleted;
                lesson.WatchedSeconds = progress.WatchedSeconds;
            }
        }

        return Result<List<GetLessonDto>>.Ok(lessons);
    }

    public async Task<Result<GetLessonDto>> GetByIdAsync(Guid courseId, Guid id, string userId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<GetLessonDto>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && role != "Instructor")
        {
            var enrollment = await enrollmentRepository.GetEnrollment(
                e => e.CourseId == courseId &&
                e.StudentId == userId &&
                e.Status == EnrollmentStatus.Active);

            if (enrollment is null)
            {
                return Result<GetLessonDto>.Fail("You are not enrolled in this course", ErrorType.Forbidden);
            }
        }

        var lesson = await lessonRepository.GetLesson(l => l.Id == id && l.CourseId == courseId);
        if (lesson is null)
        {
            return Result<GetLessonDto>.Fail("Lesson not found", ErrorType.NotFound);
        }

        var dto = new GetLessonDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            Content = lesson.Content,
            Order = lesson.Order,
            DurationMinutes = lesson.DurationMinutes,
            CreatedAt = lesson.CreatedAt,
            CourseId = lesson.CourseId,
            VideoUrl = lesson.VideoUrl,
            VideoFilePath = lesson.VideoFilePath
        };

        if (role != "Admin" && role != "SuperAdmin" && role != "Instructor")
        {
            var progress = await lessonProgressRepository.GetProgress(userId, lesson.Id);
            if (progress is not null)
            {
                dto.IsCompleted = progress.IsCompleted;
                dto.WatchedSeconds = progress.WatchedSeconds;
            }
        }

        return Result<GetLessonDto>.Ok(dto);
    }

    public async Task<Result<GetLessonDto>> CreateAsync(Guid courseId, string instructorId, string role, CreateLessonDto dto)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<GetLessonDto>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && course.InstructorId != instructorId)
        {
            return Result<GetLessonDto>.Fail("Access denied", ErrorType.Forbidden);
        }

        var lesson = new Lesson
        {
            Title = dto.Title,
            Content = dto.Content,
            Order = dto.Order,
            DurationMinutes = dto.DurationMinutes,
            VideoUrl = dto.VideoUrl,
            CourseId = courseId
        };

        var result = await lessonRepository.CreateLesson(lesson);
        if (result == 0)
        {
            return Result<GetLessonDto>.Fail("Failed to create lesson", ErrorType.Internal);
        }

        return await GetByIdAsync(courseId, lesson.Id, instructorId, "Instructor");
    }

    public async Task<Result<GetLessonDto>> UpdateAsync(Guid courseId, Guid id, string instructorId, string role, UpdateLessonDto dto)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<GetLessonDto>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && course.InstructorId != instructorId)
        {
            return Result<GetLessonDto>.Fail("Access denied", ErrorType.Forbidden);
        }

        var lesson = await lessonRepository.GetLesson(l => l.Id == id && l.CourseId == courseId);
        if (lesson is null)
        {
            return Result<GetLessonDto>.Fail("Lesson not found", ErrorType.NotFound);
        }

        lesson.Title = dto.Title;
        lesson.Content = dto.Content;
        lesson.Order = dto.Order;
        lesson.DurationMinutes = dto.DurationMinutes;
        lesson.VideoUrl = dto.VideoUrl;

        var result = await lessonRepository.UpdateLesson(lesson);
        if (result == 0)
        {
            return Result<GetLessonDto>.Fail("Failed to update lesson", ErrorType.Internal);
        }

        return await GetByIdAsync(courseId, lesson.Id, instructorId, "Instructor");
    }

    public async Task<Result<string>> DeleteAsync(Guid courseId, Guid id, string userId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<string>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && course.InstructorId != userId)
        {
            return Result<string>.Fail("Access denied", ErrorType.Forbidden);
        }

        var lesson = await lessonRepository.GetLesson(l => l.Id == id && l.CourseId == courseId);
        if (lesson is null)
        {
            return Result<string>.Fail("Lesson not found", ErrorType.NotFound);
        }

        var result = await lessonRepository.DeleteLesson(lesson);
        if (result == 0)
        {
            return Result<string>.Fail("Failed to delete lesson", ErrorType.Internal);
        }

        return Result<string>.Ok("Lesson deleted successfully");
    }

    public async Task<Result<GetLessonDto>> MarkProgressAsync(
        Guid courseId, Guid id, string studentId, string role, MarkLessonProgressDto dto)
    {
        var course = await courseRepository.GetCourse(c => c.Id == courseId);
        if (course is null)
        {
            return Result<GetLessonDto>.Fail("Course not found", ErrorType.NotFound);
        }

        // Only enrolled students have watch progress; instructors/admins previewing
        // a course don't get a checkmark for it.
        var enrollment = await enrollmentRepository.GetEnrollment(
            e => e.CourseId == courseId &&
            e.StudentId == studentId &&
            e.Status == EnrollmentStatus.Active);

        if (enrollment is null)
        {
            return Result<GetLessonDto>.Fail("You are not enrolled in this course", ErrorType.Forbidden);
        }

        var lesson = await lessonRepository.GetLesson(l => l.Id == id && l.CourseId == courseId);
        if (lesson is null)
        {
            return Result<GetLessonDto>.Fail("Lesson not found", ErrorType.NotFound);
        }

        var progressResult = await lessonProgressRepository.Upsert(new Domain.Entities.LessonProgress
        {
            LessonId = lesson.Id,
            StudentId = studentId,
            WatchedSeconds = dto.WatchedSeconds,
            IsCompleted = dto.IsCompleted,
            CompletedAt = dto.IsCompleted ? DateTime.UtcNow : null
        });

        if (progressResult == 0)
        {
            return Result<GetLessonDto>.Fail("Failed to save progress", ErrorType.Internal);
        }

        // Recalculate the course-level percentage shown on the enrollment/dashboard.
        var allLessons = await lessonRepository.GetAll();
        var lessonIds = allLessons.Where(l => l.CourseId == courseId).Select(l => l.Id).ToList();
        if (lessonIds.Count > 0)
        {
            var completedCount = (await lessonProgressRepository.GetProgressForLessons(studentId, lessonIds))
                .Count(p => p.IsCompleted);

            enrollment.ProgressPercent = (int)Math.Round(completedCount * 100.0 / lessonIds.Count);
            if (enrollment.ProgressPercent >= 100 && enrollment.CompletedAt is null)
            {
                enrollment.CompletedAt = DateTime.UtcNow;
            }

            await enrollmentRepository.UpdateEnrollment(enrollment);
        }

        return await GetByIdAsync(courseId, lesson.Id, studentId, role);
    }
}