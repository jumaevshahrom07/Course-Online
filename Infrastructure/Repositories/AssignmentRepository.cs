using System.Linq.Expressions;
using Application.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AssignmentRepository(AppDbContext context) : IAssignmentRepository
{
    public async Task<Assignment?> GetAssignment(Expression<Func<Assignment, bool>> filter)
    {
        return await context.Assignments
            .Include(a => a.Course)
            .Include(a => a.Lesson)
            .FirstOrDefaultAsync(filter);
    }

    public async Task<List<Assignment>> GetByCourse(Guid courseId)
    {
        return await context.Assignments
            .Include(a => a.Lesson)
            .Include(a => a.Submissions)
            .Where(a => a.CourseId == courseId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<Assignment> Add(Assignment assignment)
    {
        await context.Assignments.AddAsync(assignment);
        await context.SaveChangesAsync();
        return assignment;
    }

    public async Task<int> Update(Assignment assignment)
    {
        context.Assignments.Update(assignment);
        return await context.SaveChangesAsync();
    }

    public async Task<int> Delete(Assignment assignment)
    {
        context.Assignments.Remove(assignment);
        return await context.SaveChangesAsync();
    }
}
