using System.Net;
using System.Net.Mail;
using Application.DTOs.Settings;
using Application.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class EmailService(IOptions<EmailSettings> options, ILogger<EmailService> logger) : IEmailService
{
    public async Task<bool> SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            using var smtpClient = new SmtpClient(options.Value.SmtpServer, options.Value.Port);
            smtpClient.Credentials = new NetworkCredential(options.Value.Email, options.Value.Password);
            smtpClient.EnableSsl = true;

            var mail = new MailMessage(options.Value.Email, to, subject, body);
            mail.IsBodyHtml = true;

            await smtpClient.SendMailAsync(mail);
            logger.LogInformation("Email sent to {to}", to);
            return true;
        }
        catch (Exception e)
        {
            logger.LogError("Email send failed: {Message}", e.Message); 
            return false;
        }
    }
}