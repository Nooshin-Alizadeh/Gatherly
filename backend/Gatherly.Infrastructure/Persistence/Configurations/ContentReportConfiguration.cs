using Gatherly.Domain.Entities.Moderation;
using Gatherly.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class ContentReportConfiguration : IEntityTypeConfiguration<ContentReport>
{
    public void Configure(EntityTypeBuilder<ContentReport> builder)
    {
        builder.ConfigureAuditable();

        builder.Property(report => report.ReporterUserId)
            .IsRequired();

        builder.Property(report => report.TargetType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(report => report.TargetId)
            .IsRequired();

        builder.Property(report => report.Reason)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(report => report.Description)
            .HasMaxLength(2000);

        builder.Property(report => report.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(report => report.ResolutionNotes)
            .HasMaxLength(2000);

        builder.HasIndex(report => new { report.Status, report.CreatedAtUtc });
        builder.HasIndex(report => new { report.TargetType, report.TargetId });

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
    }
}
