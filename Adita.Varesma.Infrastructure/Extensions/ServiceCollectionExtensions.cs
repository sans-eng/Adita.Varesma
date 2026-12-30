using Adita.Varesma.Application.Abstractions.BackgroundJobs;
using Adita.Varesma.Application.Abstractions.Notifications;
using Adita.Varesma.Application.Abstractions.Organization;
using Adita.Varesma.Application.Extensions;
using Adita.Varesma.Application.Abstractions;
using Adita.Varesma.Infrastructure.BackgroundJobs;
using Adita.Varesma.Infrastructure.Events;
using Adita.Varesma.Infrastructure.Notifications;
using Adita.Varesma.Infrastructure.Notifications.WebPush;
using Adita.Varesma.Infrastructure.Persistence;
using Adita.Varesma.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Adita.Varesma.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    #region Public Methods

    extension(IServiceCollection services)
    {
        /// <summary>
        /// Mendaftarkan seluruh implementasi Infrastructure memakai EF Core InMemory,
        /// lalu mendaftarkan layer Application. Mengembalikan builder agar caller
        /// bisa menambahkan registrasi lain (mis. ICurrentUser).
        /// Web Push (VAPID) aktif bila WebPushOptions terisi lengkap, mis. lewat
        /// services.Configure&lt;WebPushOptions&gt;(config.GetSection("WebPush")) atau parameter configureWebPush;
        /// bila belum, notifikasi hanya dicatat oleh InMemoryPushNotificationSender.
        /// </summary>
        public IApplicationBuilder AddInfrastructure(
            string databaseName = "Adita.Varesma",
            Action<WebPushOptions>? configureWebPush = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(databaseName);

            // Database InMemory tidak mendukung transaksi; tanpa ini BeginTransaction melempar peringatan sebagai error.
            services.AddDbContext<AppDbContext>(options => options
                .UseInMemoryDatabase(databaseName)
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));

            services.AddScoped<INeighborhoodProfileRepository, NeighborhoodProfileRepository>();
            services.AddScoped<INotificationRecipientResolver, NotificationRecipientResolver>();

            services.TryAddSingleton(TimeProvider.System);
            var webPushOptions = services.AddOptions<WebPushOptions>();
            if (configureWebPush is not null)
                webPushOptions.Configure(configureWebPush);

            services.AddSingleton<InMemoryPushNotificationSender>();
            services.AddSingleton<WebPushQueue>();
            services.AddSingleton<WebPushNotificationSender>();
            services.AddSingleton<WebPushDeliverer>();
            services.AddSingleton<IPushPublicKeyProvider, PushPublicKeyProvider>();
            services.AddHostedService<WebPushDeliveryService>();
            services.AddSingleton<IPushNotificationSender>(sp =>
                sp.GetRequiredService<IOptions<WebPushOptions>>().Value.IsConfigured
                    ? sp.GetRequiredService<WebPushNotificationSender>()
                    : sp.GetRequiredService<InMemoryPushNotificationSender>());

            services.AddSingleton<InMemoryBackgroundJobScheduler>();
            services.AddSingleton<IBackgroundJobScheduler>(sp => sp.GetRequiredService<InMemoryBackgroundJobScheduler>());
            services.AddHostedService<BackgroundJobRunner>();

            return services.AddApplication()
                .UseGenericRepository(typeof(EfRepository<>))
                .UseUnitOfWork<EfUnitOfWork>()
                .UseDomainEventDispatcher<DomainEventDispatcher>()
                .AddPollRepository<PollRepository>()
                .AddPatrolScheduleRepository<PatrolScheduleRepository>()
                .AddAssetLoanRepository<AssetLoanRepository>();
        }
    }

    #endregion Public Methods
}
