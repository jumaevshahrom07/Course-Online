using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Repositories;

public interface IScheduleRepository
{
    Task<ScheduleSlot?> GetSlot(Expression<Func<ScheduleSlot, bool>> filter);
    Task<List<ScheduleSlot>> GetByCourse(Guid courseId);
    Task<List<ScheduleSlot>> GetByCourseIds(List<Guid> courseIds);
    Task<ScheduleSlot> Add(ScheduleSlot slot);
    Task<int> Update(ScheduleSlot slot);
    Task<int> Delete(ScheduleSlot slot);
}
