using Gatherly.Domain.Entities.Moderation;
using Gatherly.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class ModerationActionConfiguration : IEntityTypeConfiguration<ModerationAction>
{
    public void Configure(EntityTypeBuilder<ModerationAction> builder)
    {
        builder.HasKey(action => action.Id);

        builder.Property(action => action.ModeratorUserId)
            .IsRequired();

        builder.Property(action => action.TargetType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(action => action.TargetId)
            .IsRequired();

        builder.Property(action => action.ActionType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(action => action.Reason)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(action => action.OccurredAtUtc)
            .IsRequired();

        builder.HasIndex(action => new { action.TargetType, action.TargetId });
        builder.HasIndex(action => action.OccurredAtUtc);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(action => action.ModeratorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ContentReport>()
            .WithMany()
            .HasForeignKey(action => action.ContentReportId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
