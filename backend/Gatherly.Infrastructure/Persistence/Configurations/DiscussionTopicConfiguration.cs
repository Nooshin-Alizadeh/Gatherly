
using Gatherly.Domain.Entities.Activities;
using Gatherly.Domain.Entities.Categories;
using Gatherly.Domain.Entities.Discussions;
using Gatherly.Domain.Entities.Events;
using Gatherly.Domain.Entities.Places;
using Gatherly.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class DiscussionTopicConfiguration : IEntityTypeConfiguration<DiscussionTopic>
{
    public void Configure(EntityTypeBuilder<DiscussionTopic> builder)
    {
        builder.ToTable("DiscussionTopics", table =>
        {
            table.HasCheckConstraint(
                "CK_DiscussionTopics_ExactlyOneSubject",
                """
                (
                    CASE WHEN [PlaceId] IS NOT NULL THEN 1 ELSE 0 END +
                    CASE WHEN [EventId] IS NOT NULL THEN 1 ELSE 0 END +
                    CASE WHEN [ActivityId] IS NOT NULL THEN 1 ELSE 0 END
                ) = 1
                """);
            table.HasCheckConstraint(
    "CK_DiscussionTopics_ValidStatus",
    "[Status] IN (1, 2, 3, 4)");
        });

        builder.ConfigureAuditable();


        builder.Property(topic => topic.Title)
            .HasMaxLength(200)
            .IsRequired();
            
        builder.Property(topic => topic.Content)
            .IsRequired()
            .HasMaxLength(10000);

        builder.Property(topic => topic.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(topic => topic.OwnerUserId)
            .IsRequired();

        builder.Property(topic => topic.CategoryId)
            .IsRequired(false);

    
        // Subject relationships
        builder.HasOne<Place>()
            .WithMany()
            .HasForeignKey(topic => topic.PlaceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Event>()
            .WithMany()
            .HasForeignKey(topic => topic.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Activity>()
            .WithMany()
            .HasForeignKey(topic => topic.ActivityId)
            .OnDelete(DeleteBehavior.Restrict);

        // Optional category relationship
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(topic => topic.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // One discussion page per subject
        builder.HasIndex(topic => topic.PlaceId)
            .IsUnique()
            .HasFilter("[PlaceId] IS NOT NULL");

        builder.HasIndex(topic => topic.EventId)
            .IsUnique()
            .HasFilter("[EventId] IS NOT NULL");

        builder.HasIndex(topic => topic.ActivityId)
            .IsUnique()
            .HasFilter("[ActivityId] IS NOT NULL");

        // Other indexes
        builder.HasIndex(topic => topic.CategoryId);

        builder.HasIndex(topic => new
        {
            topic.Status,
            topic.CreatedAtUtc
        });

        builder.HasOne<ApplicationUser>()
    .WithMany()
    .HasForeignKey(d => d.OwnerUserId)
    .OnDelete(DeleteBehavior.Restrict);

    }
}
