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

        builder.ConfigureAuditUserRelationships();
    }

    private static void ConfigureAuditUserRelationships<TEntity>(
        this EntityTypeBuilder<TEntity> builder)
        where TEntity : AuditableEntity
    {
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(entity => entity.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(entity => entity.LastUpdatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    //public static EntityTypeBuilder<TEntity>
    //    ConfigureUserAuditRelationships<TEntity>(
    //        this EntityTypeBuilder<TEntity> builder)
    //    where TEntity : AuditableEntity
    //{
    //    builder.HasOne<ApplicationUser>()
    //        .WithMany()
    //        .HasForeignKey(e => e.CreatedByUserId)
    //        .OnDelete(DeleteBehavior.Restrict);

    //    builder.HasOne<ApplicationUser>()
    //        .WithMany()
    //        .HasForeignKey(e => e.LastUpdatedByUserId)
    //        .OnDelete(DeleteBehavior.Restrict);

    //    return builder;
    //}

}
