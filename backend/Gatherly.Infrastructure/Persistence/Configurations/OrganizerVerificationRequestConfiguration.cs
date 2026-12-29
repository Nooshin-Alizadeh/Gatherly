using Gatherly.Domain.Entities.Organizers;
using Gatherly.Domain.Entities.Users;
using Gatherly.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class OrganizerVerificationRequestConfiguration : IEntityTypeConfiguration<OrganizerVerificationRequest>
{
    public void Configure(EntityTypeBuilder<OrganizerVerificationRequest> builder)
    {
        //builder.ToTable("OrganizerVerificationRequests");

        builder.ToTable("OrganizerVerificationRequests", table =>
        {
            table.HasCheckConstraint(
                "CK_OrganizerVerificationRequests_ValidStatus",
                "[Status] IN (1, 2, 3, 4)");

            table.HasCheckConstraint(
                "CK_OrganizerVerificationRequests_ReviewConsistency",
                """
        (
            [Status] = 1
            AND [ReviewedByUserId] IS NULL
            AND [ReviewedAtUtc] IS NULL
        )
        OR
        (
            [Status] IN (2, 3, 4)
            AND [ReviewedByUserId] IS NOT NULL
            AND [ReviewedAtUtc] IS NOT NULL
        )
        """);
        });

        builder.ConfigureAuditable();

        builder.Property(request => request.OrganizerProfileId)
            .IsRequired();

        builder.Property(request => request.SubmittedByUserId)
            .IsRequired();

        builder.Property(request => request.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(request => request.EvidenceDescription)
            .HasMaxLength(2000);

        builder.Property(request => request.EvidenceStorageKey)
            .HasMaxLength(500);

        builder.Property(request => request.ReviewNotes)
            .HasMaxLength(2000);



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

        // Indexes
        builder.HasIndex(request => new { request.Status, request.CreatedAtUtc });
        builder.HasIndex(request => request.OrganizerProfileId);

        //builder.HasIndex(r => r.OrganizerProfileId);

        builder.HasIndex(r => r.SubmittedByUserId);

        //builder.HasIndex(r => new
        //{
        //    r.Status,
        //    r.CreatedAtUtc
        //});

        builder.HasIndex(r => r.ReviewedByUserId);


        //identity
        builder.HasOne<ApplicationUser>()
    .WithMany()
    .HasForeignKey(r => r.SubmittedByUserId)
    .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(r => r.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}

/*
 OrganizerProfile
       |
       | 1-to-many
       |
       +---- Verification Request 1: Rejected
       |
       +---- Verification Request 2: Approved
       |
       +---- Verification Request 3: Revoked
 */