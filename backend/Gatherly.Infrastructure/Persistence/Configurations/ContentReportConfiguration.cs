using Gatherly.Domain.Entities.Moderation;
using Gatherly.Domain.Entities.Users;
using Gatherly.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class ContentReportConfiguration : IEntityTypeConfiguration<ContentReport>
{
    public void Configure(EntityTypeBuilder<ContentReport> builder)
    {
        //builder.ToTable("ContentReports");
        builder.ToTable("ContentReports", table =>
        {
            table.HasCheckConstraint(
                "CK_ContentReports_ValidStatus",
                "[Status] IN (1, 2, 3, 4)");

            table.HasCheckConstraint(
                "CK_ContentReports_ValidTargetType",
                "[TargetType] IN (1, 2, 3, 4, 5, 6)");
        });

        builder.ConfigureAuditable();

        builder.Property(report => report.ReporterUserId)
            .IsRequired();

        builder.Property(report => report.TargetType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(report => report.TargetId)
            .IsRequired();

        builder.Property(report => report.Reason)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(report => report.Description)
            .HasMaxLength(2000);

        builder.Property(report => report.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(report => report.ResolutionNotes)
            .HasMaxLength(2000);

        builder.Property(r => r.ResolvedAtUtc)
            .HasColumnType("datetimeoffset(7)");



        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(report => report.ReporterUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(report => report.AssignedModeratorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(report => report.ResolvedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes

        builder.HasIndex(r => new
        {
            r.Status,
            r.CreatedAtUtc
        });

        builder.HasIndex(r => r.ReporterUserId);

        builder.HasIndex(r => r.AssignedModeratorUserId);

        builder.HasIndex(r => new
        {
            r.TargetType,
            r.TargetId
        });

        builder.HasIndex(r => r.ResolvedByUserId);

        builder.HasOne<ApplicationUser>()
    .WithMany()
    .HasForeignKey(r => r.ReporterUserId)
    .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(r => r.AssignedModeratorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(r => r.ResolvedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
/*
 TargetType = Event
TargetId   = [Event GUID]

TargetType = Comment
TargetId   = [Comment GUID]
 */