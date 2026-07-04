using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLessonVideoFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Every statement below is idempotent (IF EXISTS / IF NOT EXISTS) on
            // purpose: the local migration history had drifted from the actual
            // database (some of these objects were already applied in an earlier
            // session whose migration file got lost when the project folder was
            // replaced). This version is safe to run no matter what's already there.
            migrationBuilder.Sql(@"ALTER TABLE ""Courses"" DROP COLUMN IF EXISTS ""IsPublished"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Courses"" ADD COLUMN IF NOT EXISTS ""Status"" text NOT NULL DEFAULT 'Draft';");
            migrationBuilder.Sql(@"ALTER TABLE ""AspNetUsers"" ADD COLUMN IF NOT EXISTS ""ShowOnLeaderboard"" boolean NOT NULL DEFAULT FALSE;");
            migrationBuilder.Sql(@"ALTER TABLE ""Lessons"" ADD COLUMN IF NOT EXISTS ""VideoFilePath"" character varying(300);");

            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS ""Assignments"" (
                    ""Id"" uuid NOT NULL,
                    ""Title"" character varying(200) NOT NULL,
                    ""Description"" text NOT NULL,
                    ""DueDate"" timestamp with time zone,
                    ""MaxScore"" integer NOT NULL,
                    ""Status"" integer NOT NULL DEFAULT 1,
                    ""CreatedAt"" timestamp with time zone NOT NULL DEFAULT now(),
                    ""CourseId"" uuid NOT NULL,
                    ""LessonId"" uuid,
                    ""CreatedByInstructorId"" text NOT NULL,
                    CONSTRAINT ""PK_Assignments"" PRIMARY KEY (""Id""),
                    CONSTRAINT ""FK_Assignments_AspNetUsers_CreatedByInstructorId"" FOREIGN KEY (""CreatedByInstructorId"") REFERENCES ""AspNetUsers""(""Id"") ON DELETE RESTRICT,
                    CONSTRAINT ""FK_Assignments_Courses_CourseId"" FOREIGN KEY (""CourseId"") REFERENCES ""Courses""(""Id"") ON DELETE CASCADE,
                    CONSTRAINT ""FK_Assignments_Lessons_LessonId"" FOREIGN KEY (""LessonId"") REFERENCES ""Lessons""(""Id"") ON DELETE SET NULL
                );");

            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS ""AuditLogEntries"" (
                    ""Id"" uuid NOT NULL,
                    ""Timestamp"" timestamp with time zone NOT NULL DEFAULT now(),
                    ""ActorUserId"" text NOT NULL,
                    ""ActorName"" character varying(100) NOT NULL,
                    ""ActorRole"" character varying(30) NOT NULL,
                    ""Action"" character varying(60) NOT NULL,
                    ""EntityType"" character varying(60),
                    ""EntityId"" character varying(100),
                    ""Description"" character varying(500) NOT NULL,
                    ""OldValue"" character varying(200),
                    ""NewValue"" character varying(200),
                    CONSTRAINT ""PK_AuditLogEntries"" PRIMARY KEY (""Id"")
                );");

            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS ""FeatureFlags"" (
                    ""Key"" character varying(80) NOT NULL,
                    ""IsEnabled"" boolean NOT NULL,
                    ""Description"" character varying(300),
                    ""UpdatedAt"" timestamp with time zone NOT NULL DEFAULT now(),
                    CONSTRAINT ""PK_FeatureFlags"" PRIMARY KEY (""Key"")
                );");

            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS ""ScheduleSlots"" (
                    ""Id"" uuid NOT NULL,
                    ""CourseId"" uuid NOT NULL,
                    ""DayOfWeek"" integer NOT NULL,
                    ""StartTime"" time NOT NULL,
                    ""EndTime"" time NOT NULL,
                    ""Location"" character varying(200),
                    ""EffectiveFrom"" date,
                    ""EffectiveTo"" date,
                    ""CreatedAt"" timestamp with time zone NOT NULL DEFAULT now(),
                    CONSTRAINT ""PK_ScheduleSlots"" PRIMARY KEY (""Id""),
                    CONSTRAINT ""FK_ScheduleSlots_Courses_CourseId"" FOREIGN KEY (""CourseId"") REFERENCES ""Courses""(""Id"") ON DELETE CASCADE
                );");

            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS ""Submissions"" (
                    ""Id"" uuid NOT NULL,
                    ""AssignmentId"" uuid NOT NULL,
                    ""StudentId"" text NOT NULL,
                    ""Status"" integer NOT NULL DEFAULT 1,
                    ""Content"" text,
                    ""AttachmentUrl"" character varying(500),
                    ""SubmittedAt"" timestamp with time zone,
                    ""Score"" integer,
                    ""InstructorFeedback"" character varying(2000),
                    ""GradedAt"" timestamp with time zone,
                    ""HelpRequested"" boolean NOT NULL,
                    ""HelpRequestNote"" character varying(500),
                    CONSTRAINT ""PK_Submissions"" PRIMARY KEY (""Id""),
                    CONSTRAINT ""FK_Submissions_AspNetUsers_StudentId"" FOREIGN KEY (""StudentId"") REFERENCES ""AspNetUsers""(""Id"") ON DELETE RESTRICT,
                    CONSTRAINT ""FK_Submissions_Assignments_AssignmentId"" FOREIGN KEY (""AssignmentId"") REFERENCES ""Assignments""(""Id"") ON DELETE CASCADE
                );");

            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_Assignments_CourseId"" ON ""Assignments"" (""CourseId"");");
            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_Assignments_CreatedByInstructorId"" ON ""Assignments"" (""CreatedByInstructorId"");");
            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_Assignments_DueDate"" ON ""Assignments"" (""DueDate"");");
            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_Assignments_LessonId"" ON ""Assignments"" (""LessonId"");");
            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_AuditLogEntries_Action"" ON ""AuditLogEntries"" (""Action"");");
            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_AuditLogEntries_ActorUserId"" ON ""AuditLogEntries"" (""ActorUserId"");");
            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_AuditLogEntries_Timestamp"" ON ""AuditLogEntries"" (""Timestamp"");");
            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_ScheduleSlots_CourseId"" ON ""ScheduleSlots"" (""CourseId"");");
            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_ScheduleSlots_DayOfWeek"" ON ""ScheduleSlots"" (""DayOfWeek"");");
            migrationBuilder.Sql(@"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_Submissions_AssignmentId_StudentId"" ON ""Submissions"" (""AssignmentId"", ""StudentId"");");
            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_Submissions_StudentId"" ON ""Submissions"" (""StudentId"");");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP TABLE IF EXISTS ""AuditLogEntries"";");
            migrationBuilder.Sql(@"DROP TABLE IF EXISTS ""FeatureFlags"";");
            migrationBuilder.Sql(@"DROP TABLE IF EXISTS ""Submissions"";");
            migrationBuilder.Sql(@"DROP TABLE IF EXISTS ""ScheduleSlots"";");
            migrationBuilder.Sql(@"DROP TABLE IF EXISTS ""Assignments"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Lessons"" DROP COLUMN IF EXISTS ""VideoFilePath"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Courses"" DROP COLUMN IF EXISTS ""Status"";");
            migrationBuilder.Sql(@"ALTER TABLE ""AspNetUsers"" DROP COLUMN IF EXISTS ""ShowOnLeaderboard"";");
            migrationBuilder.Sql(@"ALTER TABLE ""Courses"" ADD COLUMN IF NOT EXISTS ""IsPublished"" boolean NOT NULL DEFAULT FALSE;");
        }
    }
}
