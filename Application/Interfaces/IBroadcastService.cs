using Application.Common;
using Application.DTOs.BroadcastDto;

namespace Application.Interfaces;

public interface IBroadcastService
{
    // Instructor may only target CourseStudents on their own course;
    // SuperAdmin/Admin may use any audience.
    Task<Result<GetBroadcastDto>> SendAsync(CreateBroadcastDto dto, string senderId, string senderRole);

    // Everything visible to this caller given their role/enrollments, newest first.
    Task<Result<List<GetBroadcastDto>>> GetMyFeedAsync(string userId, string role, int count = 20);
}
