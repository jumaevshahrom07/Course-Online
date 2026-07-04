using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AttendanceDto;

public class MarkAttendanceBulkDto
{
    // Session date this attendance batch refers to (defaults to today if not sent).
    public DateTime? SessionDate { get; set; }

    [Required, MinLength(1)]
    public List<MarkAttendanceDto> Records { get; set; } = [];
}
