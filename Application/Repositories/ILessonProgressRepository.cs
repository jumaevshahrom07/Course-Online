using Domain.Entities;

namespace Application.Repositories;

public interface ILessonProgressRepository
{
    Task<LessonProgress?> GetProgress(string studentId, Guid lessonId);
    Task<List<LessonProgress>> GetProgressForLessons(string studentId, IEnumerable<Guid> lessonIds);

    // Bulk version for aggregate views (leaderboard) — avoids one query per
    // student when scoring a whole cohort's course progress at once.
    Task<List<LessonProgress>> GetProgressForStudentsAndLessons(IEnumerable<string> studentIds, IEnumerable<Guid> lessonIds);

    Task<int> Upsert(LessonProgress progress);
}
