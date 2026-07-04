using System.Linq.Expressions;
using Application.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ScheduleRepository(AppDbContext context) : IScheduleRepository
{
    public async Task<ScheduleSlot?> GetSlot(Expression<Func<ScheduleSlot, bool>> filter)
    {
        return await context.ScheduleSlots
            .Include(s => s.Course)
            .FirstOrDefaultAsync(filter);
    }

    public async Task<List<ScheduleSlot>> GetByCourse(Guid courseId)
    {
        return await context.ScheduleSlots
            .Where(s => s.CourseId == courseId)
            .OrderBy(s => s.DayOfWeek).ThenBy(s => s.StartTime)
            .ToListAsync();
    }

    public async Task<List<ScheduleSlot>> GetByCourseIds(List<Guid> courseIds)
    {
        return await context.ScheduleSlots
            .Include(s => s.Course)
            .ThenInclude(c => c.Instructor)
            .Where(s => courseIds.Contains(s.CourseId))
            .OrderBy(s => s.DayOfWeek).ThenBy(s => s.StartTime)
            .ToListAsync();
    }

    public async Task<ScheduleSlot> Add(ScheduleSlot slot)
    {
        await context.ScheduleSlots.AddAsync(slot);
        await context.SaveChangesAsync();
        return slot;
    }

    public async Task<int> Update(ScheduleSlot slot)
    {
        context.ScheduleSlots.Update(slot);
        return await context.SaveChangesAsync();
    }

    public async Task<int> Delete(ScheduleSlot slot)
    {
        context.ScheduleSlots.Remove(slot);
        return await context.SaveChangesAsync();
    }
}
