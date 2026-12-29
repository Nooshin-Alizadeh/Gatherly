using Gatherly.Domain.Entities.Users;
using Gatherly.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
{
    public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
    {
        //builder.ToTable("OrganizerProfiles");
        builder.ConfigureAuditable();

        builder.Property(profile => profile.OwnerUserId)
            .IsRequired();

        builder.Property(profile => profile.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(profile => profile.Description)
            .HasMaxLength(2000);

        builder.Property(profile => profile.WebsiteUrl)
            .HasMaxLength(500);

        builder.Property(profile => profile.ContactEmail)
            .HasMaxLength(254);

        

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(profile => profile.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);
        // Indexes
        builder.HasIndex(profile => profile.OwnerUserId)
            .IsUnique();//?
        builder.HasIndex(o => o.Name);

        builder.HasOne<ApplicationUser>()
    .WithMany()
    .HasForeignKey(o => o.OwnerUserId)
    .OnDelete(DeleteBehavior.Restrict);
    }
}
