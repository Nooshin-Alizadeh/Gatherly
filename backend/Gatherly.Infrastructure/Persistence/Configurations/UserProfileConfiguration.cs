using Gatherly.Domain.Entities.Users;
using Gatherly.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        //builder.ToTable("UserProfiles");
        builder.ConfigureAuditable();

        builder.Property(profile => profile.DisplayName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(profile => profile.Bio)
            .HasMaxLength(1000);
            //.HasMaxLength(500);

        builder.Property(profile => profile.AvatarStorageKey)
            .HasMaxLength(500);
        // Index
        builder.HasIndex(u => u.DisplayName);

        // One-to-one relationship with ASP.NET Core Identity
        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<UserProfile>(profile => profile.Id)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
