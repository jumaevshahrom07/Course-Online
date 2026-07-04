using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Repositories;

public interface ILessonRepository
{
    Task<IQueryable<Lesson>> GetAll();
    Task<Lesson?> GetLesson(Expression<Func<Lesson, bool>> filter);
    Task<int> CreateLesson(Lesson lesson);
    Task<int> UpdateLesson(Lesson lesson);
    Task<int> DeleteLesson(Lesson lesson);
}