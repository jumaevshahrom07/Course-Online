using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Repositories;

public interface ISubmissionRepository
{
    Task<Submission?> GetSubmission(Expression<Func<Submission, bool>> filter);
    Task<List<Submission>> GetByAssignment(Guid assignmentId);
    Task<List<Submission>> GetByStudent(string studentId);
    Task<List<Submission>> GetByAssignmentIds(List<Guid> assignmentIds);

    // Upsert keyed by (AssignmentId, StudentId) — same pattern as
    // AttendanceRepository.Upsert. Used both when a student first touches an
    // assignment (creates a NotStarted/InProgress row) and when they submit.
    Task<int> Upsert(Submission submission);
}
