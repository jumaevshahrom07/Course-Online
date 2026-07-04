using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Repositories;

public interface ICourseRepository
{
    Task<IQueryable<Course>> GetAll();
    Task<Course?> GetCourse(Expression<Func<Course, bool>> filter);
    Task<int> CreateCourse(Course course);
    Task<int> UpdateCourse(Course course);
    Task<int> DeleteCourse(Course course);
}