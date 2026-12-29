using Gatherly.Domain.Entities.Categories;
using Gatherly.Domain.Entities.Events;
using Gatherly.Domain.Entities.Places;
using Gatherly.Domain.Entities.Users;
using Gatherly.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        // Table
        //builder.ToTable("Events");
        // Table and database constraints
        builder.ToTable("Events", table =>
        {
            table.HasCheckConstraint(
                "CK_Events_ValidDateRange",
                "[EndsAtUtc] > [StartsAtUtc]");
        });

        builder.ConfigureAuditable();

        builder.Property(eventEntity => eventEntity.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(eventEntity => eventEntity.Description)
            .HasMaxLength(10000)
            .IsRequired();

        //builder.Property(eventEntity => eventEntity.Status)
        //    .HasConversion<string>()
        //    .HasMaxLength(30)
        //    .IsRequired();
        //mapping.Map(s => s.BusinessType).CustomType<BusinessObjectType>();
        builder.Property(e => e.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(eventEntity => eventEntity.StartsAtUtc)
            .IsRequired();

        builder.Property(eventEntity => eventEntity.EndsAtUtc)
            .IsRequired();
        builder.Property(e => e.PlaceId)
            .IsRequired(false);
        //builder.HasIndex(eventEntity => eventEntity.StartsAtUtc);
        //builder.HasIndex(eventEntity => eventEntity.Status);

        // Indexes
        builder.HasIndex(e => e.OrganizerProfileId);

        builder.HasIndex(e => e.CategoryId);

        builder.HasIndex(e => e.PlaceId);

        builder.HasIndex(e => new
        {
            e.Status,
            e.StartsAtUtc
        });

        builder.HasIndex(e => new
        {
            e.CategoryId,
            e.Status,
            e.StartsAtUtc
        });
        // Relationships
        // Category relationship
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(eventEntity => eventEntity.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        // Organizer relationship
        builder.HasOne<OrganizerProfile>()
            .WithMany()
            .HasForeignKey(eventEntity => eventEntity.OrganizerProfileId)
            .OnDelete(DeleteBehavior.Restrict);
        // Optional Place relationship
        builder.HasOne<Place>()
            .WithMany()
            .HasForeignKey(eventEntity => eventEntity.PlaceId)
            .OnDelete(DeleteBehavior.Restrict);
            //.OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(eventEntity => eventEntity.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
