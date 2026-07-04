using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackGroundService;

public class MyHangfireService(IServiceScopeFactory serviceScopeFactory, ILogger<MyHangfireService> logger)
{
    public async Task DeleteUnconfirmedUsers()
    {
        logger.LogInformation("Hangfire: старт удаления: {Time}", DateTime.UtcNow);

        await using var scope = serviceScopeFactory.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var cutOff = DateTime.UtcNow.AddDays(-3);
        var usersToDelete = await userManager.Users
            .Where(u => !u.EmailConfirmed && u.CreatedAt < cutOff)
            .ToListAsync();

        if (usersToDelete.Count <= 0)
        {
            logger.LogInformation("Hangfire: нет пользователей для удаления");
            return;
        }

        foreach (var user in usersToDelete)
        {
            await userManager.DeleteAsync(user);
        }

        logger.LogInformation("Hangfire: удалено {Count} пользователей: {Time}",
            usersToDelete.Count, DateTime.UtcNow);
    }
}