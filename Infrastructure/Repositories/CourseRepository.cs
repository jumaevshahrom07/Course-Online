using System.Linq.Expressions;
using Application.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class CourseRepository(AppDbContext context, ILogger<CourseRepository> logger) : ICourseRepository
{
    public Task<IQueryable<Course>> GetAll()
    {
        var query = context.Courses
            .Include(c => c.Category)
            .Include(c => c.Instructor)
            .Include(c => c.Lessons)
            .Include(c => c.Enrollments)
            .Include(c => c.Reviews)
            .AsQueryable();
        return Task.FromResult(query);
    }

    public async Task<Course?> GetCourse(Expression<Func<Course, bool>> filter)
    {
        return await context.Courses
            .Include(c => c.Category)
            .Include(c => c.Instructor)
            .Include(c => c.Lessons)
            .Include(c => c.Enrollments)
            .Include(c => c.Reviews)
            .FirstOrDefaultAsync(filter);
    }

    public async Task<int> CreateCourse(Course course)
    {
        try
        {
            await context.Courses.AddAsync(course);
            return await context.SaveChangesAsync();
        }

        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }

    public async Task<int> UpdateCourse(Course course)
    {
        try
        {
            context.Courses.Update(course);
            return await context.SaveChangesAsync();
        }

        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }

    public async Task<int> DeleteCourse(Course course)
    {
        try
        {
            context.Courses.Remove(course);
            return await context.SaveChangesAsync();
        }
        
        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }
}