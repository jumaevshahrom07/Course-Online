using Application.Common;
using Application.DTOs.LessonDto;

namespace Application.Interfaces;

public interface ILessonService
{
    Task<Result<List<GetLessonDto>>> GetAllAsync(Guid courseId, string userId, string role);
    Task<Result<GetLessonDto>> GetByIdAsync(Guid courseId, Guid id, string userId, string role);
    Task<Result<GetLessonDto>> CreateAsync(Guid courseId, string instructorId, string role, CreateLessonDto dto);
    Task<Result<GetLessonDto>> UpdateAsync(Guid courseId, Guid id, string instructorId, string role, UpdateLessonDto dto);
    Task<Result<string>> DeleteAsync(Guid courseId, Guid id, string userId, string role);
    Task<Result<GetLessonDto>> MarkProgressAsync(Guid courseId, Guid id, string studentId, string role, MarkLessonProgressDto dto);
}