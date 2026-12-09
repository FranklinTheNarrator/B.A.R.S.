using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Auth;

public sealed class DemoUserSeedService(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration) : IHostedService
{
    private static readonly (string Login, string PasswordKey)[] DemoUsers =
    [
        ("student.one", "DemoUsers:student.one:Password"),
        ("teacher.one", "DemoUsers:teacher.one:Password"),
        ("sysadmin.one", "DemoUsers:sysadmin.one:Password"),
        ("sysadmin.two", "DemoUsers:sysadmin.two:Password")
    ];

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        var changed = false;

        foreach (var (login, passwordKey) in DemoUsers)
        {
            var password = configuration[passwordKey]
                ?? throw new InvalidOperationException(
                    $"Demo account password is missing from User Secrets or environment configuration: {passwordKey}.");
            var user = await dbContext.Users
                .SingleOrDefaultAsync(item => item.Login == login, cancellationToken)
                ?? throw new InvalidOperationException(
                    $"Demo user '{login}' is missing. Apply the EF Core migrations first.");

            if (string.IsNullOrEmpty(user.PasswordHash))
            {
                user.PasswordHash = passwordHasher.HashPassword(user, password);
                changed = true;
            }
        }

        if (changed)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
