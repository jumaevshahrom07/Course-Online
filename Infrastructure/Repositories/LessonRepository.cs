using System.Linq.Expressions;
using Application.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class LessonRepository(AppDbContext context, ILogger<LessonRepository> logger) : ILessonRepository
{
    public Task<IQueryable<Lesson>> GetAll()
    {
        var query = context.Lessons
            .Include(l => l.Course)
            .AsQueryable();
        return Task.FromResult(query);
    }

    public async Task<Lesson?> GetLesson(Expression<Func<Lesson, bool>> filter)
    {
        return await context.Lessons
            .Include(l => l.Course)
            .FirstOrDefaultAsync(filter);
    }

    public async Task<int> CreateLesson(Lesson lesson)
    {
        try
        {
            await context.Lessons.AddAsync(lesson);
            return await context.SaveChangesAsync();
        }

        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }

    public async Task<int> UpdateLesson(Lesson lesson)
    {
        try
        {
            context.Lessons.Update(lesson);
            return await context.SaveChangesAsync();
        }

        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }

    public async Task<int> DeleteLesson(Lesson lesson)
    {
        try
        {
            context.Lessons.Remove(lesson);
            return await context.SaveChangesAsync();
        }
        
        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }
}