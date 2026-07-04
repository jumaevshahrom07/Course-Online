using Domain.Enums;

namespace Application.DTOs.AssignmentDto;

// Assignment × Student grid for one course — the heatmap widget from design
// spec section 3.4 ("сетка Задача×Студент с цветовой шкалой"). One cell per
// (assignment, student) pair; missing pairs are filled in as NotStarted by
// the service so the grid is always rectangular even for students who never
// opened the assignment.
public class AssignmentHeatmapDto
{
    public List<AssignmentHeatmapColumnDto> Assignments { get; set; } = [];
    public List<AssignmentHeatmapRowDto> Students { get; set; } = [];
}

public class AssignmentHeatmapColumnDto
{
    public Guid AssignmentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
}

public class AssignmentHeatmapRowDto
{
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;

    // Keyed by AssignmentId (as string, for easy JSON/JS consumption on the
    // heatmap grid) -> cell status.
    public Dictionary<string, SubmissionStatus> Cells { get; set; } = new();
}
