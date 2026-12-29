using Adita.Varesma.Domain.Organization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adita.Varesma.Infrastructure.Persistence.Configurations.Organization
{
    public sealed class NeighborhoodProfileConfiguration : IEntityTypeConfiguration<NeighborhoodProfile>
    {
        public void Configure(EntityTypeBuilder<NeighborhoodProfile> builder)
        {
            builder.ToTable("NeighborhoodProfiles", t =>
                t.HasCheckConstraint(
                    "CK_NeighborhoodProfiles_SingletonId",
                    $"\"Id\" = {NeighborhoodProfile.SingletonId}"));
            // PostgreSQL: "Id" = 1 | SQL Server: [Id] = 1 | MySQL: `Id` = 1

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.RtRwCode)
                .IsRequired()
                .HasMaxLength(NeighborhoodProfile.MaxRtRwCodeLength);

            builder.Property(x => x.NeighborhoodName)
                .IsRequired()
                .HasMaxLength(NeighborhoodProfile.MaxNameLength);

            builder.Property(x => x.SecretariatAddress)
                .IsRequired()
                .HasMaxLength(NeighborhoodProfile.MaxAddressLength);

            builder.Property(x => x.PhoneNumber)
                .HasMaxLength(NeighborhoodProfile.MaxPhoneLength);

            builder.Property(x => x.Email)
                .HasMaxLength(NeighborhoodProfile.MaxEmailLength);

            builder.Property(x => x.LogoPath)
                .HasMaxLength(NeighborhoodProfile.MaxPathLength);

            builder.Property(x => x.StampPath)
                .HasMaxLength(NeighborhoodProfile.MaxPathLength);
        }
    }
}