using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motivation.Domain.Entities.Kpis;
using Motivation.Domain.ValueObjects;
using Motivation.Infrastructure.Converters;

namespace Motivation.Infrastructure.Configurations
{
    internal class KpiTargetConfiguration : IEntityTypeConfiguration<KpiTarget>
    {
        public void Configure(EntityTypeBuilder<KpiTarget> builder)
        {
            builder.ToTable("kpi_targets");

            builder.HasKey(x => x.Id);
            
            builder
                .Property(x => x.Id)
                .ValueGeneratedNever();

            builder
                .Property(x => x.Target)
                .IsRequired()
                .HasConversion(x => x.Value, x => TargetValue.Create(x).Result);

            builder
                .HasOne(x => x.Employee)
                .WithMany(x => x.TargetHistory)
                .HasPrincipalKey(x => x.Id);

            builder.Property(x => x.ValidFrom).IsRequired().HasConversion
            (
                src => src.Kind == DateTimeKind.Utc ? src : DateTime.SpecifyKind(src, DateTimeKind.Utc),
                dst => dst.Kind == DateTimeKind.Utc ? dst : DateTime.SpecifyKind(dst, DateTimeKind.Utc)
            );

            builder.Property(x => x.ValidTo).IsRequired().HasConversion
            (
                src => src.Kind == DateTimeKind.Utc ? src : DateTime.SpecifyKind(src, DateTimeKind.Utc),
                dst => dst.Kind == DateTimeKind.Utc ? dst : DateTime.SpecifyKind(dst, DateTimeKind.Utc)
            );

            builder
                .Property(x => x.KpiFact)
                .HasColumnName("KpiFact")
                .HasColumnType("jsonb")
                .IsRequired(false)
                .HasConversion(new KpiFactValueConverter());
        }
    }
}
