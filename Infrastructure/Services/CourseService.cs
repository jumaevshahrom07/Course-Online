using Application.Common;
using Application.DTOs.CourseDto;
using Application.Interfaces;
using Application.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class CourseService(
    ICourseRepository courseRepository,
    ICategoryRepository categoryRepository,
    IWebHostEnvironment env) : ICourseService
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSize = 5 * 1024 * 1024;

    public async Task<Result<PagedResult<GetCourseDto>>> GetAllAsync(CourseFilterDto filter)
    {
        var query = await courseRepository.GetAll();

        if (!string.IsNullOrEmpty(filter.Search))
            query = query.Where(c =>
            c.Title.ToLower().Contains(filter.Search.ToLower()) ||
            c.Description.ToLower().Contains(filter.Search.ToLower()));

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(c => c.CategoryId == filter.CategoryId);
        }

        if (filter.Level.HasValue)
        {
            query = query.Where(c => c.Level == filter.Level);
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(c => c.Price >= filter.MinPrice);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(c => c.Price <= filter.MaxPrice);
        }

        // Filter DTO still calls this "IsPublished" (matches what MvcApp's
        // course list filter sends) but Course itself moved to a Status enum
        // a while back — translate true/false to the two statuses a public
        // listing cares about rather than exposing Draft/Closed as a 3-way filter here.
        if (filter.IsPublished.HasValue)
        {
            query = filter.IsPublished.Value
                ? query.Where(c => c.Status == CourseStatus.Published)
                : query.Where(c => c.Status != CourseStatus.Published);
        }

        query = filter.SortBy switch
        {
            "price" => filter.SortDescending ? query.OrderByDescending(c => c.Price) : query.OrderBy(c => c.Price),
            "createdAt" => filter.SortDescending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),
            "rating" => filter.SortDescending ? query.OrderByDescending(c => c.Reviews.Average(r => (double?)r.Rating) ?? 0) : query.OrderBy(c => c.Reviews.Average(r => (double?)r.Rating) ?? 0),
            _ => query.OrderByDescending(c => c.CreatedAt)
        };

        var totalRecords = query.Count();

        var pageSize = Math.Clamp(filter.PageSize, 1, 1000);
        var courses = query
            .Skip((filter.Page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new GetCourseDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                ThumbnailPath = c.ThumbnailPath,
                Price = c.Price,
                Level = c.Level,
                Status = c.Status,
                CreatedAt = c.CreatedAt,
                CategoryId = c.CategoryId,
                CategoryName = c.Category.Name,
                InstructorId = c.InstructorId,
                InstructorName = c.Instructor.FullName,
                LessonCount = c.Lessons.Count,
                EnrollmentCount = c.Enrollments.Count,
                AverageRating = c.Reviews.Any() ? c.Reviews.Average(r => r.Rating) : 0
            })
            .ToList();

        return Result<PagedResult<GetCourseDto>>.Ok(
            PagedResult<GetCourseDto>.Ok(courses, totalRecords, filter.Page, pageSize)
        );
    }

    public async Task<Result<GetCourseDto>> GetByIdAsync(Guid id)
    {
        var course = await courseRepository.GetCourse(c => c.Id == id);
        if (course is null)
            return Result<GetCourseDto>.Fail("Course not found", ErrorType.NotFound);

        return Result<GetCourseDto>.Ok(new GetCourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            ThumbnailPath = course.ThumbnailPath,
            Price = course.Price,
            Level = course.Level,
            Status = course.Status,
            CreatedAt = course.CreatedAt,
            CategoryId = course.CategoryId,
            CategoryName = course.Category.Name,
            InstructorId = course.InstructorId,
            InstructorName = course.Instructor.FullName,
            LessonCount = course.Lessons.Count,
            EnrollmentCount = course.Enrollments.Count,
            AverageRating = course.Reviews.Any() ? course.Reviews.Average(r => r.Rating) : 0
        });
    }

    public async Task<Result<GetCourseDto>> CreateAsync(string instructorId, CreateCourseDto dto)
    {
        var category = await categoryRepository.GetCategory(c => c.Id == dto.CategoryId);
        if (category is null)
        {
            return Result<GetCourseDto>.Fail("Category not found", ErrorType.NotFound);
        }

        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            Level = dto.Level,
            CategoryId = dto.CategoryId,
            InstructorId = instructorId,
            Status = dto.Status ?? CourseStatus.Draft
        };

        var result = await courseRepository.CreateCourse(course);
        if (result == 0)
        {
            return Result<GetCourseDto>.Fail("Failed to create course", ErrorType.Internal);
        }

        return await GetByIdAsync(course.Id);
    }

    public async Task<Result<GetCourseDto>> UpdateAsync(Guid id, string instructorId, string role, UpdateCourseDto dto)
    {
        var course = await courseRepository.GetCourse(c => c.Id == id);
        if (course is null)
        {
            return Result<GetCourseDto>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && course.InstructorId != instructorId)
        {
            return Result<GetCourseDto>.Fail("Access denied", ErrorType.Forbidden);
        }

        var category = await categoryRepository.GetCategory(c => c.Id == dto.CategoryId);
        if (category is null)
        {
            return Result<GetCourseDto>.Fail("Category not found", ErrorType.NotFound);
        }

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.Price = dto.Price;
        course.Level = dto.Level;
        course.CategoryId = dto.CategoryId;
        if (dto.Status.HasValue)
        {
            course.Status = dto.Status.Value;
        }

        var result = await courseRepository.UpdateCourse(course);
        if (result == 0)
        {
            return Result<GetCourseDto>.Fail("Failed to update course", ErrorType.Internal);
        }

        return await GetByIdAsync(course.Id);
    }

    public async Task<Result<string>> DeleteAsync(Guid id, string userId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == id);
        if (course is null)
        {
            return Result<string>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && course.InstructorId != userId)
        {
            return Result<string>.Fail("Access denied", ErrorType.Forbidden);
        }

        var result = await courseRepository.DeleteCourse(course);
        if (result == 0)
        {
            return Result<string>.Fail("Failed to delete course", ErrorType.Internal);
        }

        return Result<string>.Ok("Course deleted successfully");
    }

    public async Task<Result<string>> PublishAsync(Guid id, string instructorId, string role)
    {
        var course = await courseRepository.GetCourse(c => c.Id == id);
        if (course is null)
        {
            return Result<string>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && course.InstructorId != instructorId)
        {
            return Result<string>.Fail("Access denied", ErrorType.Forbidden);
        }

        // Toggle Draft <-> Published. Closed courses are left alone by this
        // action on purpose — "publish/unpublish" is a Draft<->Published
        // switch, not a general status setter; use a dedicated action for
        // closing a course if that's needed later.
        course.Status = course.Status == CourseStatus.Published
            ? CourseStatus.Draft
            : CourseStatus.Published;

        var result = await courseRepository.UpdateCourse(course);
        if (result == 0)
        {
            return Result<string>.Fail("Failed to update course", ErrorType.Internal);
        }

        return Result<string>.Ok(course.Status == CourseStatus.Published ? "Course published" : "Course unpublished");
    }

    public async Task<Result<string>> UploadThumbnailAsync(Guid id, string instructorId, string role, IFormFile file, string baseUrl)
    {
        var course = await courseRepository.GetCourse(c => c.Id == id);
        if (course is null)
        {
            return Result<string>.Fail("Course not found", ErrorType.NotFound);
        }

        if (role != "Admin" && role != "SuperAdmin" && course.InstructorId != instructorId)
        {
            return Result<string>.Fail("Access denied", ErrorType.Forbidden);
        }

        if (file == null || file.Length == 0)
        {
            return Result<string>.Fail("File is empty", ErrorType.Validation);
        }

        var ext = Path.GetExtension(file.FileName).ToLower();
        if (!AllowedExtensions.Contains(ext))
        {
            return Result<string>.Fail("Only jpg, png, webp allowed", ErrorType.Validation);
        }

        if (file.Length > MaxFileSize)
        {
            return Result<string>.Fail("File size must be less than 5MB", ErrorType.Validation);
        }

        var uploadFolder = Path.Combine(env.WebRootPath, "uploads", "thumbnails");
        if (!Directory.Exists(uploadFolder))
        {
            Directory.CreateDirectory(uploadFolder);
        }

        if (!string.IsNullOrEmpty(course.ThumbnailPath))
        {
            var oldPath = Path.Combine(env.WebRootPath, course.ThumbnailPath.TrimStart('/'));
            if (File.Exists(oldPath))
            {
                File.Delete(oldPath);
            }
        }

        var fileName = $"{id}_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}{ext}";
        var fullPath = Path.Combine(uploadFolder, fileName);

        using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        course.ThumbnailPath = $"/uploads/thumbnails/{fileName}";
        await courseRepository.UpdateCourse(course);

        return Result<string>.Ok(baseUrl + course.ThumbnailPath);
    }
}