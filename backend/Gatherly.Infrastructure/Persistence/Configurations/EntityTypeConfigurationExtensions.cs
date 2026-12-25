using Gatherly.Domain.Entities.Common;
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
            .IsRequired();

        builder.Property(entity => entity.CreatedByUserId)
            .IsRequired(false);

        builder.Property(entity => entity.UpdatedAtUtc)
            .IsRequired(false);

        builder.Property(entity => entity.LastUpdatedByUserId)
            .IsRequired(false);
    }
}
