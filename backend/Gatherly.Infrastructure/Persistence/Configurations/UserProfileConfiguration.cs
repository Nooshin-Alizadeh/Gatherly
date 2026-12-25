using Gatherly.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ConfigureAuditable();

        builder.Property(profile => profile.DisplayName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(profile => profile.Bio)
            .HasMaxLength(500);

        builder.Property(profile => profile.AvatarStorageKey)
            .HasMaxLength(500);
    }
}
