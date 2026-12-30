using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Adita.Varesma.Infrastructure.Identity;

/// <summary>
/// Membuat role dasar dan akun admin awal. Database InMemory kosong setiap aplikasi start,
/// jadi seeding dijalankan di setiap startup.
/// </summary>
public sealed class IdentitySeeder(
    IServiceScopeFactory scopeFactory,
    IOptions<IdentitySeedOptions> options,
    IHostEnvironment environment,
    ILogger<IdentitySeeder> logger) : IHostedService
{
    #region Public Methods

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new ApplicationRole(role));
        }

        var seed = options.Value;
        if (await userManager.FindByNameAsync(seed.AdminUserName) is not null)
            return;

        var password = seed.AdminPassword;
        var generated = false;
        if (string.IsNullOrWhiteSpace(password))
        {
            if (!environment.IsDevelopment())
            {
                logger.LogWarning("IdentitySeed:AdminPassword belum diisi; akun admin tidak dibuat.");
                return;
            }

            password = GeneratePassword();
            generated = true;
        }

        var admin = new ApplicationUser(seed.AdminUserName) { Email = seed.AdminEmail, EmailConfirmed = true };
        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
        {
            logger.LogError("Gagal membuat akun admin: {Errors}", string.Join("; ", result.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRoleAsync(admin, AppRoles.Admin);

        if (generated)
            logger.LogWarning("Akun admin Development dibuat. UserName: {UserName}, Password: {Password}", seed.AdminUserName, password);
        else
            logger.LogInformation("Akun admin {UserName} dibuat.", seed.AdminUserName);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    #endregion Public Methods

    #region Private Methods

    private static string GeneratePassword()
    {
        // Prefiks menjamin lolos kebijakan default (huruf besar, kecil, angka, simbol).
        return "Va!1" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
    }

    #endregion Private Methods
}
