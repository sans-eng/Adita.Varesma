using Adita.Varesma.Domain.Residency;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adita.Varesma.Infrastructure.Persistence.Configurations.Residency;

public sealed class ResidentConfiguration : IEntityTypeConfiguration<Resident>
{
    #region Public Methods

    public void Configure(EntityTypeBuilder<Resident> builder)
    {
        builder.Property(x => x.NationalId)
            .HasConversion(
                nik => nik == null ? null : nik.Value,
                value => value == null ? null : new NationalId(value));
    }

    #endregion Public Methods
}
