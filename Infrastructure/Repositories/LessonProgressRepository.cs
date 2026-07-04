using Application.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class LessonProgressRepository(AppDbContext context, ILogger<LessonProgressRepository> logger)
    : ILessonProgressRepository
{
    public async Task<LessonProgress?> GetProgress(string studentId, Guid lessonId)
    {
        return await context.LessonProgresses
            .FirstOrDefaultAsync(p => p.StudentId == studentId && p.LessonId == lessonId);
    }

    public async Task<List<LessonProgress>> GetProgressForLessons(string studentId, IEnumerable<Guid> lessonIds)
    {
        return await context.LessonProgresses
            .Where(p => p.StudentId == studentId && lessonIds.Contains(p.LessonId))
            .ToListAsync();
    }

    public async Task<List<LessonProgress>> GetProgressForStudentsAndLessons(IEnumerable<string> studentIds, IEnumerable<Guid> lessonIds)
    {
        return await context.LessonProgresses
            .Where(p => studentIds.Contains(p.StudentId) && lessonIds.Contains(p.LessonId))
            .ToListAsync();
    }

    public async Task<int> Upsert(LessonProgress progress)
    {
        try
        {
            var existing = await context.LessonProgresses
                .FirstOrDefaultAsync(p => p.StudentId == progress.StudentId && p.LessonId == progress.LessonId);

            if (existing is null)
            {
                await context.LessonProgresses.AddAsync(progress);
            }
            else
            {
                // Watched position only ever moves forward; a completed lesson stays completed.
                existing.WatchedSeconds = Math.Max(existing.WatchedSeconds, progress.WatchedSeconds);
                existing.IsCompleted = existing.IsCompleted || progress.IsCompleted;
                existing.CompletedAt ??= progress.IsCompleted ? DateTime.UtcNow : null;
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
