using Gatherly.Domain.Entities.Categories;
using Gatherly.Domain.Entities.Events;
using Gatherly.Domain.Entities.Places;
using Gatherly.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ConfigureAuditable();

        builder.Property(eventEntity => eventEntity.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(eventEntity => eventEntity.Description)
            .IsRequired();

        builder.Property(eventEntity => eventEntity.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(eventEntity => eventEntity.StartsAtUtc)
            .IsRequired();

        builder.Property(eventEntity => eventEntity.EndsAtUtc)
            .IsRequired();

        builder.HasIndex(eventEntity => eventEntity.StartsAtUtc);
        builder.HasIndex(eventEntity => eventEntity.Status);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(eventEntity => eventEntity.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<OrganizerProfile>()
            .WithMany()
            .HasForeignKey(eventEntity => eventEntity.OrganizerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Place>()
            .WithMany()
            .HasForeignKey(eventEntity => eventEntity.PlaceId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(eventEntity => eventEntity.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
