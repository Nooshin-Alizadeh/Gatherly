using Gatherly.Domain.Entities.Moderation;
using Gatherly.Domain.Entities.Users;
using Gatherly.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class ModerationActionConfiguration : IEntityTypeConfiguration<ModerationAction>
{
    public void Configure(EntityTypeBuilder<ModerationAction> builder)
    {
        //builder.ToTable("ModerationActions");
        builder.ToTable("ModerationActions", table =>
        {
            table.HasCheckConstraint(
                "CK_ModerationActions_ValidTargetType",
                "[TargetType] IN (1, 2, 3, 4, 5, 6)");

            table.HasCheckConstraint(
                "CK_ModerationActions_ValidActionType",
                "[ActionType] IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10)");
        });

        builder.HasKey(action => action.Id);

        builder.Property(action => action.ModeratorUserId)
            .IsRequired();

        builder.Property(action => action.TargetType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(action => action.TargetId)
            .IsRequired();

        builder.Property(action => action.ActionType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(action => action.Reason)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(action => action.OccurredAtUtc)
            .IsRequired();


        

        // Optional relationship to ContentReport
        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(action => action.ModeratorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ContentReport>()
            .WithMany()
            .HasForeignKey(action => action.ContentReportId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        //builder.HasIndex(action => new { action.TargetType, action.TargetId });
        //builder.HasIndex(action => action.OccurredAtUtc);
        builder.HasIndex(a => a.ModeratorUserId);

        builder.HasIndex(a => new
        {
            a.TargetType,
            a.TargetId,
            a.OccurredAtUtc
        });

        builder.HasIndex(a => a.ContentReportId);

        builder.HasOne<ApplicationUser>()
    .WithMany()
    .HasForeignKey(a => a.ModeratorUserId)
    .OnDelete(DeleteBehavior.Restrict);
    }
}
