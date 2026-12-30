using Adita.Varesma.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adita.Varesma.Infrastructure.Persistence.Configurations.Notifications;

public sealed class WebPushSubscriptionConfiguration : IEntityTypeConfiguration<WebPushSubscription>
{
    #region Public Methods

    public void Configure(EntityTypeBuilder<WebPushSubscription> builder)
    {
        builder.ToTable("WebPushSubscriptions");

        builder.Property(x => x.Endpoint).IsRequired().HasMaxLength(WebPushSubscription.MaxEndpointLength);
        builder.Property(x => x.P256dh).IsRequired().HasMaxLength(WebPushSubscription.MaxKeyLength);
        builder.Property(x => x.Auth).IsRequired().HasMaxLength(WebPushSubscription.MaxKeyLength);
        builder.Property(x => x.UserAgent).HasMaxLength(WebPushSubscription.MaxUserAgentLength);

        builder.HasIndex(x => x.Endpoint).IsUnique();
        builder.HasIndex(x => x.UserId);
    }

    #endregion Public Methods
}
