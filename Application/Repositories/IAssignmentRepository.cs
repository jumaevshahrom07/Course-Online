using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Repositories;

public interface IAssignmentRepository
{
    Task<Assignment?> GetAssignment(Expression<Func<Assignment, bool>> filter);
    Task<List<Assignment>> GetByCourse(Guid courseId);
    Task<Assignment> Add(Assignment assignment);
    Task<int> Update(Assignment assignment);
    Task<int> Delete(Assignment assignment);
}
