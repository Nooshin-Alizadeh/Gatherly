using Gatherly.Domain.Entities.Categories;
using Gatherly.Domain.Entities.Moderation;
using Gatherly.Domain.Entities.Users;
using Gatherly.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class ModeratorAssignmentConfiguration : IEntityTypeConfiguration<ModeratorAssignment>
{
    public void Configure(EntityTypeBuilder<ModeratorAssignment> builder)
    {
        //builder.ToTable("ModeratorAssignments");
        builder.ToTable("ModeratorAssignments", table =>
        {
            builder.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_ModeratorAssignments_ValidCountryCode",
                    "LEN([CountryCode]) = 2 " +
                    "AND [CountryCode] NOT LIKE '%[^A-Z]%' " +
                    "AND [CountryCode] = UPPER([CountryCode])");
            });
            //    table.HasCheckConstraint(
            //        "CK_ModeratorAssignments_ValidCountryCode",
            //        """
            //LEN([CountryCode]) = 2
            //AND [CountryCode] NOT LIKE '%[^A-Z]%'
            //""");

            table.HasCheckConstraint(
                "CK_ModeratorAssignments_CityRequiresRegion",
                "[City] IS NULL OR [Region] IS NOT NULL");

            table.HasCheckConstraint(
                "CK_ModeratorAssignments_RevocationConsistency",
                """
        (
            [RevokedAtUtc] IS NULL
            AND [RevokedByUserId] IS NULL
        )
        OR
        (
            [RevokedAtUtc] IS NOT NULL
            AND [RevokedByUserId] IS NOT NULL
        )
        """);
        });

        builder.ConfigureAuditable();

        builder.Property(assignment => assignment.ModeratorUserId)
            .IsRequired();

        builder.Property(assignment => assignment.CategoryId)
            .IsRequired();

        builder.Property(assignment => assignment.CountryCode)
            .HasMaxLength(2)
            .IsRequired()
            .IsUnicode(false);

        builder.Property(assignment => assignment.Region)
            .HasMaxLength(100);

        builder.Property(assignment => assignment.City)
            .HasMaxLength(100);

        builder.Property(assignment => assignment.AssignedByUserId)
            .IsRequired();

        builder.Property(assignment => assignment.RevocationReason)
            .HasMaxLength(1000);

        
        // Category relationship
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(assignment => assignment.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes

        builder.HasIndex(assignment => new
        {
            assignment.ModeratorUserId,
            assignment.CategoryId,
            assignment.CountryCode,
            assignment.Region,
            assignment.City
        });

        builder.HasIndex(a => a.ModeratorUserId);

        builder.HasIndex(a => a.CategoryId);

        //builder.HasIndex(a => new
        //{
        //    a.ModeratorUserId,
        //    a.CategoryId,
        //    a.CountryCode
        //});

        builder.HasIndex(a => a.RevokedAtUtc);

        builder.HasOne<ApplicationUser>()
    .WithMany()
    .HasForeignKey(a => a.ModeratorUserId)
    .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(a => a.AssignedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(a => a.RevokedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
