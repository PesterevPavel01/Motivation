using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motivation.Domain.Entities.Kpis;
using Motivation.Domain.ValueObjects;

namespace Motivation.Infrastructure.Configurations;

internal sealed class ExternalSourceKpiConfiguration : IEntityTypeConfiguration<ExternalSourceKpi>
{
    public void Configure(EntityTypeBuilder<ExternalSourceKpi> builder)
    {
        builder
            .Property(x => x.ExternalSourceKey)
            .HasMaxLength(ExternalSourceKeyValue.MaxLength)
            .HasConversion(
                x => x.Value,
                x => ExternalSourceKeyValue.Create(x).Result);
    }
}
