using Gatherly.Domain.Entities.Categories;
using Gatherly.Domain.Entities.Moderation;
using Gatherly.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class ModeratorAssignmentConfiguration : IEntityTypeConfiguration<ModeratorAssignment>
{
    public void Configure(EntityTypeBuilder<ModeratorAssignment> builder)
    {
        builder.ConfigureAuditable();

        builder.Property(assignment => assignment.ModeratorUserId)
            .IsRequired();

        builder.Property(assignment => assignment.CategoryId)
            .IsRequired();

        builder.Property(assignment => assignment.CountryCode)
            .HasMaxLength(2)
            .IsRequired();

        builder.Property(assignment => assignment.Region)
            .HasMaxLength(100);

        builder.Property(assignment => assignment.City)
            .HasMaxLength(100);

        builder.Property(assignment => assignment.AssignedByUserId)
            .IsRequired();

        builder.Property(assignment => assignment.RevocationReason)
            .HasMaxLength(1000);

        builder.HasIndex(assignment => new
        {
            assignment.ModeratorUserId,
            assignment.CategoryId,
            assignment.CountryCode,
            assignment.Region,
            assignment.City
        });

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(assignment => assignment.ModeratorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(assignment => assignment.AssignedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(assignment => assignment.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
