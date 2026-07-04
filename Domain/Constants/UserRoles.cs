namespace Domain.Constants;

public static class UserRoles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Admin = "Admin";
    public const string Moderator = "Moderator";
    public const string Instructor = "Instructor";
    public const string Student = "Student";

    /// <summary>All roles that exist in the system, used for seeding.</summary>
    public static readonly string[] All =
        [SuperAdmin, Admin, Moderator, Instructor, Student];

    /// <summary>SuperAdmin + Admin — platform-wide management (users, courses, categories, enrollments).</summary>
    public static readonly string[] AdminTier = [SuperAdmin, Admin];

    /// <summary>Roles that can see/manage content moderation (reviews, reports).</summary>
    public static readonly string[] StaffTier = [SuperAdmin, Admin, Moderator];

    /// <summary>Roles that own course content (lessons, schedule, attendance, assignments) for their own courses.</summary>
    public static readonly string[] TeachingTier = [SuperAdmin, Admin, Instructor];
}