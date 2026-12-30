using Adita.Varesma.Application.Abstractions.Identity;
using Adita.Varesma.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Adita.Varesma.Infrastructure.Identity;

public static class IdentityBuilderExtensions
{
    #region Public Methods

    extension(IdentityBuilder builder)
    {
        /// <summary>
        /// Menghubungkan ASP.NET Core Identity ke AppDbContext dan mendaftarkan IIdentityService serta seeder.
        /// </summary>
        public IdentityBuilder AddVaresmaIdentityStores()
        {
            builder.AddEntityFrameworkStores<AppDbContext>()
                .AddClaimsPrincipalFactory<ApplicationUserClaimsPrincipalFactory>()
                .AddDefaultTokenProviders();

            builder.Services.AddOptions<IdentitySeedOptions>();
            builder.Services.AddScoped<IIdentityService, IdentityService>();
            builder.Services.AddHostedService<IdentitySeeder>();
            return builder;
        }
    }

    #endregion Public Methods
}
