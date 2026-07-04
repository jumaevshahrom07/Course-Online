using System.Linq.Expressions;
using Application.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class EnrollmentRepository(AppDbContext context, ILogger<EnrollmentRepository> logger) : IEnrollmentRepository
{
    public Task<IQueryable<Enrollment>> GetAll()
    {
        var query = context.Enrollments
            .Include(e => e.Course)
            .Include(e => e.Student)
            .AsQueryable();
        return Task.FromResult(query);
    }

    public async Task<Enrollment?> GetEnrollment(Expression<Func<Enrollment, bool>> filter)
    {
        return await context.Enrollments
            .Include(e => e.Course)
            .Include(e => e.Student)
            .FirstOrDefaultAsync(filter);
    }

    public async Task<int> CreateEnrollment(Enrollment enrollment)
    {
        try
        {
            await context.Enrollments.AddAsync(enrollment);
            return await context.SaveChangesAsync();
        }

        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }

    public async Task<int> UpdateEnrollment(Enrollment enrollment)
    {
        try
        {
            context.Enrollments.Update(enrollment);
            return await context.SaveChangesAsync();
        }

        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }

    public async Task<int> DeleteEnrollment(Enrollment enrollment)
    {
        try
        {
            context.Enrollments.Remove(enrollment);
            return await context.SaveChangesAsync();
        }
        
        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }
}