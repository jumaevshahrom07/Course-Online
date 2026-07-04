using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Repositories;

public interface IEnrollmentRepository
{
    Task<IQueryable<Enrollment>> GetAll();
    Task<Enrollment?> GetEnrollment(Expression<Func<Enrollment, bool>> filter);
    Task<int> CreateEnrollment(Enrollment enrollment);
    Task<int> UpdateEnrollment(Enrollment enrollment);
    Task<int> DeleteEnrollment(Enrollment enrollment);
}