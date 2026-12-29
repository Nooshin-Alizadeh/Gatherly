using Gatherly.Domain.Entities.Common;
using Gatherly.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

internal static class EntityTypeConfigurationExtensions
{
    public static void ConfigureAuditable<TEntity>(
        this EntityTypeBuilder<TEntity> builder)
        where TEntity : AuditableEntity
    {
        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.CreatedAtUtc)
            .HasColumnType("datetimeoffset(7)")
            .IsRequired();

        builder.Property(entity => entity.CreatedByUserId)
            .IsRequired(false);

        builder.Property(entity => entity.UpdatedAtUtc)
            .HasColumnType("datetimeoffset(7)")
            .IsRequired(false);

        builder.Property(entity => entity.LastUpdatedByUserId)
            .IsRequired(false);

        builder.HasOne<ApplicationUser>()
    .WithMany()
    .HasForeignKey(d => d.CreatedByUserId)
    .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(d => d.LastUpdatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
