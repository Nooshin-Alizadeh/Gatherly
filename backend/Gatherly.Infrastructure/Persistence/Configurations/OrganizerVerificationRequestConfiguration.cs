using Gatherly.Domain.Entities.Organizers;
using Gatherly.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class OrganizerVerificationRequestConfiguration : IEntityTypeConfiguration<OrganizerVerificationRequest>
{
    public void Configure(EntityTypeBuilder<OrganizerVerificationRequest> builder)
    {
        builder.ConfigureAuditable();

        builder.Property(request => request.OrganizerProfileId)
            .IsRequired();

        builder.Property(request => request.SubmittedByUserId)
            .IsRequired();

        builder.Property(request => request.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(request => request.EvidenceDescription)
            .HasMaxLength(2000);

        builder.Property(request => request.EvidenceStorageKey)
            .HasMaxLength(500);

        builder.Property(request => request.ReviewNotes)
            .HasMaxLength(2000);

        builder.HasIndex(request => new { request.Status, request.CreatedAtUtc });
        builder.HasIndex(request => request.OrganizerProfileId);

        builder.HasOne<OrganizerProfile>()
            .WithMany()
            .HasForeignKey(request => request.OrganizerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(request => request.SubmittedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(request => request.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
