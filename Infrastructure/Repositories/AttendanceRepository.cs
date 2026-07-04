using System.Linq.Expressions;
using Application.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class AttendanceRepository(AppDbContext context, ILogger<AttendanceRepository> logger)
    : IAttendanceRepository
{
    public Task<IQueryable<Attendance>> GetAll()
    {
        var query = context.Attendances
            .Include(a => a.Lesson)
            .Include(a => a.Student)
            .Include(a => a.Course)
            .AsQueryable();
        return Task.FromResult(query);
    }

    public async Task<Attendance?> GetAttendance(Expression<Func<Attendance, bool>> filter)
    {
        return await context.Attendances
            .Include(a => a.Lesson)
            .Include(a => a.Student)
            .Include(a => a.Course)
            .FirstOrDefaultAsync(filter);
    }

    public async Task<List<Attendance>> GetByLesson(Guid lessonId)
    {
        return await context.Attendances
            .Include(a => a.Student)
            .Where(a => a.LessonId == lessonId)
            .ToListAsync();
    }

    public async Task<List<Attendance>> GetByCourse(Guid courseId)
    {
        return await context.Attendances
            .Include(a => a.Student)
            .Include(a => a.Lesson)
            .Where(a => a.CourseId == courseId)
            .ToListAsync();
    }

    public async Task<List<Attendance>> GetByStudentAndCourse(string studentId, Guid courseId)
    {
        return await context.Attendances
            .Include(a => a.Lesson)
            .Where(a => a.StudentId == studentId && a.CourseId == courseId)
            .OrderBy(a => a.Lesson.Order)
            .ToListAsync();
    }

    public async Task<int> Upsert(Attendance attendance)
    {
        try
        {
            var existing = await context.Attendances
                .FirstOrDefaultAsync(a => a.StudentId == attendance.StudentId && a.LessonId == attendance.LessonId);

            if (existing is null)
            {
                await context.Attendances.AddAsync(attendance);
            }
            else
            {
                existing.Status = attendance.Status;
                existing.Note = attendance.Note;
                existing.SessionDate = attendance.SessionDate;
                existing.MarkedByInstructorId = attendance.MarkedByInstructorId;
                existing.UpdatedAt = DateTime.UtcNow;
            }

            return await context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }
}
