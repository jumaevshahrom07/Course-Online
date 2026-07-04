using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Repositories;

public interface IAttendanceRepository
{
    Task<IQueryable<Attendance>> GetAll();
    Task<Attendance?> GetAttendance(Expression<Func<Attendance, bool>> filter);
    Task<List<Attendance>> GetByLesson(Guid lessonId);
    Task<List<Attendance>> GetByCourse(Guid courseId);
    Task<List<Attendance>> GetByStudentAndCourse(string studentId, Guid courseId);
    Task<int> Upsert(Attendance attendance);
}
