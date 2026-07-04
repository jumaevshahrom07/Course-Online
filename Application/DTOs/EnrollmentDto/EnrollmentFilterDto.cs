using Domain.Enums;

namespace Application.DTOs.EnrollmentDto;

public class EnrollmentFilterDto
{
    public string? Search { get; set; }
    public EnrollmentStatus? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
