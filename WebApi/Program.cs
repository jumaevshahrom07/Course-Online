using Domain.Entities;
using WebApi.Hubs;
using WebApi.Realtime;
using Domain.Constants;
using System.Text.Json.Serialization;
using Application.Interfaces;
using Application.Services;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;
using WebApi.Middlewares;
using Infrastructure;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.IdentityModel.Tokens;
using Infrastructure.Services;
using Infrastructure.Seed;
using Microsoft.AspNetCore.Identity;
using Application.DTOs.Settings;
using System.Security.Claims;
//------------------------------------
using Hangfire;
using Hangfire.PostgreSql;
using Infrastructure.BackGroundService;
using Microsoft.OpenApi;
using Infrastructure.Interfaces;
using Infrastructure.Repositories;
using Application.Repositories;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

Log.Logger = new LoggerConfiguration().WriteTo.Console().WriteTo.File("logs/log.txt").CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// IWebHostEnvironment.WebRootPath only gets set automatically if wwwroot already
// exists on disk at startup. If it's missing (e.g. fresh clone, deploy that skipped
// empty folders), WebRootPath stays null and any Path.Combine(env.WebRootPath, ...)
// (e.g. course thumbnail uploads) throws "Value cannot be null. (Parameter 'path1')".
// Create it up front and point WebRootPath at it explicitly so uploads always work.
var wwwrootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
Directory.CreateDirectory(Path.Combine(wwwrootPath, "uploads", "thumbnails"));
builder.Environment.WebRootPath = wwwrootPath;

builder.Host.UseSerilog();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddMemoryCache();
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "AuthApp:";
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("MyPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000", "https://myapp.com", "http://localhost:5209",
                "http://localhost:5105", "https://localhost:7009")
            .AllowAnyMethod()
            .AllowAnyHeader()
            // Required for SignalR's live audit-log feed (AuditLogHub) — the
            // browser's SignalR client on BlazorApp's origin needs
            // credentialed cross-origin requests for the connection
            // negotiate handshake to work.
            .AllowCredentials();
    });
});

builder.Services.AddSignalR();

// --- Rate limiting -------------------------------------------------------
// "AuthPolicy": tight per-IP limit on login/register/reset-password to blunt
// brute-force and credential-stuffing attempts against the auth endpoints.
// "GlobalPolicy": generous but real ceiling on everything else so a single
// client (or a script) can't hammer the API and starve other users.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("AuthPolicy", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 300,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<ILessonRepository, LessonRepository>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddScoped<ILessonProgressRepository, LessonProgressRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();
builder.Services.AddScoped<ISubmissionRepository, SubmissionRepository>();
builder.Services.AddScoped<IScheduleRepository, ScheduleRepository>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ILessonService, LessonService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<ILeaderboardService, LeaderboardService>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IFeatureFlagService, FeatureFlagService>();
builder.Services.AddScoped<IVideoUploadService, VideoUploadService>();
builder.Services.AddScoped<IAuditBroadcaster, SignalRAuditBroadcaster>();
builder.Services.AddScoped<IBroadcastService, BroadcastService>();

// Kestrel's multipart form parser caps individual file parts at 128MB by
// default, separately from [RequestSizeLimit] on the controller action —
// both need raising for video uploads to actually get through.
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 500L * 1024 * 1024;
});

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAiAssistantService, AiAssistantService>();
builder.Services.AddHttpClient("GrokApi", client =>
{
    client.BaseAddress = new Uri("https://api.groq.com/openai/v1/");
    client.Timeout = TimeSpan.FromSeconds(30);
});
builder.Services.Configure<GrokSettings>(builder.Configuration.GetSection("Grok"));
builder.Services.AddScoped<SendEmailJob>();
builder.Services.AddScoped<IMemoryCacheService, MemoryCacheService>();
builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();
builder.Services.AddScoped<MyHangfireService>();
builder.Services.AddScoped<IAvatarService, AvatarService>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
builder.Configuration.GetConnectionString("DefaultConnection")));

//----------------------------------------

builder.Services.AddHangfire(config => config.UsePostgreSqlStorage(options => options.UseNpgsqlConnection(
builder.Configuration.GetConnectionString("DefaultConnection"))));
builder.Services.AddHangfireServer();

builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.User.RequireUniqueEmail = true;

    // Lock the account out for a while after repeated failed logins, so a
    // brute-forced password guess is throttled even if the IP-based rate
    // limiter above is bypassed (e.g. via a botnet).
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// --- Authorization policies -----------------------------------------------
// Centralized here instead of scattered [Authorize(Roles = "...")] strings
// across controllers, per the access matrix in MEGA_PROMPT_v2 section 1.
// Tier arrays live in Domain.Constants.UserRoles so both WebApi and MvcApp
// (via shared reasoning, not shared code) agree on who's in which tier.
builder.Services.AddAuthorization(options =>
{
    // Users (Student/Instructor accounts) — SuperAdmin + Admin only.
    options.AddPolicy("ManageUsers", p => p.RequireRole(UserRoles.AdminTier));

    // Admin accounts themselves — SuperAdmin only.
    options.AddPolicy("ManageAdmins", p => p.RequireRole(UserRoles.SuperAdmin));

    // Categories — full CRUD for SuperAdmin/Admin; Moderator gets a narrower
    // "rename/merge duplicates" policy checked separately in the controller.
    options.AddPolicy("ManageCategories", p => p.RequireRole(UserRoles.AdminTier));
    options.AddPolicy("ModerateCategories", p => p.RequireRole(UserRoles.StaffTier));

    // Courses/Lessons — SuperAdmin/Admin manage all; Instructor manages own
    // (ownership itself is still checked in the service/controller, this
    // policy only gates "is this role allowed to attempt a write at all").
    options.AddPolicy("ManageCourses", p => p.RequireRole(UserRoles.TeachingTier));
    options.AddPolicy("ManageLessons", p => p.RequireRole(UserRoles.TeachingTier));
    options.AddPolicy("ManageSchedule", p => p.RequireRole(UserRoles.TeachingTier));

    // Attendance — Instructor marks for own courses, SuperAdmin/Admin read all + reports.
    options.AddPolicy("MarkAttendance", p => p.RequireRole(UserRoles.TeachingTier));
    options.AddPolicy("ViewAllAttendance", p => p.RequireRole(UserRoles.AdminTier));

    // Reviews — Moderator can Approve/Hide/Flag but nothing else platform-wide.
    options.AddPolicy("ModerateReviews", p => p.RequireRole(UserRoles.StaffTier));

    // Enrollments — SuperAdmin/Admin manage all.
    options.AddPolicy("ManageEnrollments", p => p.RequireRole(UserRoles.AdminTier));

    // Platform settings (brand, email templates, feature flags, maintenance mode).
    options.AddPolicy("ManageSettings", p => p.RequireRole(UserRoles.SuperAdmin));
    options.AddPolicy("ViewSettings", p => p.RequireRole(UserRoles.AdminTier));

    // Audit log — SuperAdmin sees everything, Admin sees a filtered view
    // (filtering to "own actions" happens in the query, not the policy).
    options.AddPolicy("ViewAuditLog", p => p.RequireRole(UserRoles.AdminTier));

    // Impersonation and feature flags — SuperAdmin only, always logged.
    options.AddPolicy("Impersonate", p => p.RequireRole(UserRoles.SuperAdmin));
    options.AddPolicy("ManageFeatureFlags", p => p.RequireRole(UserRoles.SuperAdmin));

    // Broadcasts — SuperAdmin/Admin to everyone, Instructor to own students
    // (audience scoping happens in the service, not the policy).
    options.AddPolicy("SendBroadcast", p => p.RequireRole(UserRoles.SuperAdmin, UserRoles.Admin, UserRoles.Instructor));
});

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!)
        ),

        RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.Zero
    };

    // SignalR's browser client can't attach an Authorization header to the
    // WebSocket handshake, so it sends the JWT as ?access_token=... instead —
    // this reads it from there specifically for the hub path, leaving normal
    // header-based auth for every other endpoint untouched.
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "API", Version = "v1" });
    options.SwaggerDoc("v2", new() { Title = "API", Version = "v2" });

    options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First()); 

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token"
    });

    options.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var recurringJobManager = services.GetRequiredService<IRecurringJobManager>();
    recurringJobManager.AddOrUpdate<SendEmailJob>(
        "send-email",
        x => x.SendEmail(),
        Cron.Never);

    recurringJobManager.AddOrUpdate<MyHangfireService>(
    "delete-users",
    x => x.DeleteUnconfirmedUsers
    (),
    Cron.Monthly);

    Console.WriteLine("Seed Started");
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    await SeedData.SeedAsync(roleManager, userManager);

    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await SeedData.SeedSampleCoursesAsync(dbContext, userManager);

    Console.WriteLine("Seed Finished");
}

if (app.Environment.IsDevelopment())
{
    app.UseHangfireDashboard("/hangfire"); // -------------------------
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    // HSTS only makes sense (and is only safe) once you're actually serving
    // over HTTPS in a real deployment — skip it locally.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCors("MyPolicy");

// Baseline security headers on every response. Doesn't replace a reverse-proxy
// / WAF config, but costs nothing and closes a few easy default-config gaps
// (clickjacking via iframes, MIME-sniffing, leaking the full referrer).
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    context.Response.Headers.Remove("Server");
    await next();
});

app.UseRateLimiter();
app.UseStaticFiles();
app.UseMiddleware<LoggingMiddleware>();
app.UseMiddleware<ExceptionMiddleware2>();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<MaintenanceModeMiddleware>();
app.MapControllers();
app.MapHub<AuditLogHub>("/hubs/auditlog");
app.Run();