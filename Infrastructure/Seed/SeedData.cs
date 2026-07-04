using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence.DataContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seed;

public class SeedData
{
    public static async Task SeedAsync(
        RoleManager<IdentityRole> roleManager,
        UserManager<User> userManager)
    {
        foreach (var role in UserRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var seedUsers = new List<(string Email, string FullName, string Password, string Role)>
        {
            ("shahromdzumaev61@gmail.com", "Jumaev Shahrom (BOSS)", "js0770", UserRoles.SuperAdmin),
            ("a47142406@gmail.com", "Student A47142406", "s11032013", UserRoles.Student),
            ("vrrns402@gmail.com", "Instructor Vrrns402", "i31011983", UserRoles.Instructor),
            ("sarifovrahmon4@gmail.com", "Sarifov Rahmon", "s123456", UserRoles.Student),
            ("jumaevakbar16@gmail.com", "Jumaev Akbar", "s22072009", UserRoles.Student),
            ("davlatovekub2@gmail.com", "Davlatov Ekub", "s123456", UserRoles.Student),
            ("jumaevshahrom61@gmail.com", "Jumaev Shahrom", "a15112007", UserRoles.Admin),
            ("vojibjon937773497@gmail.com", "Vojibjon Moderator", "m16051981", UserRoles.Moderator),
        };

        foreach (var seedUser in seedUsers)
        {
            var existingUser = await userManager.FindByEmailAsync(seedUser.Email);
            if (existingUser != null)
            {
                continue;
            }

            var user = new User
            {
                UserName = seedUser.Email,
                Email = seedUser.Email,
                FullName = seedUser.FullName,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, seedUser.Password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, seedUser.Role);
                Console.WriteLine($"{seedUser.Role} created successfully: {seedUser.Email}");
            }
            else
            {
                Console.WriteLine($"User creation failed: {seedUser.Email}");
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"{error.Code} - {error.Description}");
                }
            }
        }

        Console.WriteLine("Seed finished");
    }

    // Sample courses/lessons so there's something to click around in
    // immediately after a fresh database, instead of having to create
    // courses by hand every single time you reset. Idempotent — bails out
    // if any course already exists, so it never duplicates on restart.
    public static async Task SeedSampleCoursesAsync(AppDbContext context, UserManager<User> userManager)
    {
        if (await context.Courses.AnyAsync())
        {
            return;
        }

        var instructor = await userManager.FindByEmailAsync("vrrns402@gmail.com");
        if (instructor is null)
        {
            Console.WriteLine("Sample course seed skipped — seed instructor not found yet");
            return;
        }

        var categories = new[]
        {
            new Category { Name = "Web Development", Description = "Frontend and backend web courses" },
            new Category { Name = "Data Science", Description = "Data analysis, ML and statistics" },
            new Category { Name = "Design", Description = "UI/UX and graphic design" },
        };
        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();

        var courses = new[]
        {
            new Course
            {
                Title = "Complete ASP.NET Core MVC",
                Description = "Build real-world web apps with ASP.NET Core MVC from scratch.",
                Price = 49.99m,
                Level = CourseLevel.Intermediate,
                Status = CourseStatus.Published,
                CategoryId = categories[0].Id,
                InstructorId = instructor.Id
            },
            new Course
            {
                Title = "Data Science with Python",
                Description = "Pandas, NumPy and scikit-learn for real data analysis projects.",
                Price = 59.99m,
                Level = CourseLevel.Beginner,
                Status = CourseStatus.Published,
                CategoryId = categories[1].Id,
                InstructorId = instructor.Id
            },
            new Course
            {
                Title = "UI/UX Design Fundamentals",
                Description = "Learn the principles of user-centered design and prototyping.",
                Price = 39.99m,
                Level = CourseLevel.Beginner,
                Status = CourseStatus.Draft,
                CategoryId = categories[2].Id,
                InstructorId = instructor.Id
            },
        };
        await context.Courses.AddRangeAsync(courses);
        await context.SaveChangesAsync();

        var lessons = new List<Lesson>();
        foreach (var course in courses)
        {
            for (var i = 1; i <= 3; i++)
            {
                lessons.Add(new Lesson
                {
                    Title = $"{course.Title} — Lesson {i}",
                    Content = "Sample lesson content — replace with the real material.",
                    Order = i,
                    DurationMinutes = 15,
                    CourseId = course.Id
                });
            }
        }
        await context.Lessons.AddRangeAsync(lessons);
        await context.SaveChangesAsync();

        Console.WriteLine($"Seeded {courses.Length} sample courses with {lessons.Count} lessons");
    }
}
