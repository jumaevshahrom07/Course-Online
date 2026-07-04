using Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Domain.Entities;

namespace Infrastructure.BackGroundService;

public class SendEmailJob(IEmailService emailService, UserManager<User> userManager)
{
    public async Task SendEmail()
    {
        // Dev placeholder — replace with a real recipient list or wire this up to
        // pull addresses from configuration before scheduling it for real use.
        var to = new string[]
        {
            "test@example.com"
        };
        var subject = "Send Email";
        var body = "How are You?";

        foreach (var s in to)
        {
            await emailService.SendEmailAsync(s, subject, body);
        }

        var users = userManager.Users
            .Where(u =>  u.EmailConfirmed)
            .Select(u => u.Email!)
            .ToList();

        foreach (var email in users)
        {
            await emailService.SendEmailAsync(email, "Новости", "Привет от нашего сервиса!");
        }
    }
}