using System.Linq.Expressions;
using Application.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class SubmissionRepository(AppDbContext context, ILogger<SubmissionRepository> logger)
    : ISubmissionRepository
{
    public async Task<Submission?> GetSubmission(Expression<Func<Submission, bool>> filter)
    {
        return await context.Submissions
            .Include(s => s.Student)
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(filter);
    }

    public async Task<List<Submission>> GetByAssignment(Guid assignmentId)
    {
        return await context.Submissions
            .Include(s => s.Student)
            .Where(s => s.AssignmentId == assignmentId)
            .ToListAsync();
    }

    public async Task<List<Submission>> GetByStudent(string studentId)
    {
        return await context.Submissions
            .Include(s => s.Assignment)
            .ThenInclude(a => a.Course)
            .Where(s => s.StudentId == studentId)
            .ToListAsync();
    }

    public async Task<List<Submission>> GetByAssignmentIds(List<Guid> assignmentIds)
    {
        return await context.Submissions
            .Include(s => s.Student)
            .Where(s => assignmentIds.Contains(s.AssignmentId))
            .ToListAsync();
    }

    public async Task<int> Upsert(Submission submission)
    {
        try
        {
            var existing = await context.Submissions.FirstOrDefaultAsync(
                s => s.AssignmentId == submission.AssignmentId && s.StudentId == submission.StudentId);

            if (existing is null)
            {
                await context.Submissions.AddAsync(submission);
            }
            else
            {
                existing.Status = submission.Status;
                if (submission.Content is not null) existing.Content = submission.Content;
                if (submission.AttachmentUrl is not null) existing.AttachmentUrl = submission.AttachmentUrl;
                if (submission.SubmittedAt is not null) existing.SubmittedAt = submission.SubmittedAt;
                if (submission.Score is not null) existing.Score = submission.Score;
                if (submission.InstructorFeedback is not null) existing.InstructorFeedback = submission.InstructorFeedback;
                if (submission.GradedAt is not null) existing.GradedAt = submission.GradedAt;
                existing.HelpRequested = submission.HelpRequested;
                if (submission.HelpRequestNote is not null) existing.HelpRequestNote = submission.HelpRequestNote;
            }

            return await context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to upsert submission");
            return 0;
        }
    }
}
