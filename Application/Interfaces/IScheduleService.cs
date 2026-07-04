using Application.Common;
using Application.DTOs.ScheduleDto;

namespace Application.Interfaces;

public interface IScheduleService
{
    // Instructor (own course) / Admin / SuperAdmin manage slots.
    Task<Result<GetScheduleSlotDto>> CreateAsync(Guid courseId, string instructorId, string role, UpsertScheduleSlotDto dto);
    Task<Result<GetScheduleSlotDto>> UpdateAsync(Guid slotId, string instructorId, string role, UpsertScheduleSlotDto dto);
    Task<Result<bool>> DeleteAsync(Guid slotId, string instructorId, string role);

    // One course's slots — R for SuperAdmin/Admin (all), Instructor (own),
    // Student (enrolled courses only).
    Task<Result<List<GetScheduleSlotDto>>> GetByCourseAsync(Guid courseId, string userId, string role);

    // Weekly grid (hours × days) scoped by role: Instructor sees own courses'
    // slots, SuperAdmin/Admin see the whole platform, Student sees their
    // enrolled courses — this is the "недельная сетка" widget, design spec 3.4.
    Task<Result<List<GetScheduleSlotDto>>> GetWeeklyGridAsync(string userId, string role);

    // Resolves the weekly recurrence to the single next concrete session —
    // powers the Instructor "Сегодня" widget and Student countdown widget.
    Task<Result<NextSessionDto?>> GetNextSessionAsync(string userId, string role);
}
