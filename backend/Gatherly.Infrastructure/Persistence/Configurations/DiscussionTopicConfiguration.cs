using Gatherly.Domain.Entities.Categories;
using Gatherly.Domain.Entities.Discussions;
using Gatherly.Domain.Entities.Events;
using Gatherly.Domain.Entities.Places;
using Gatherly.Domain.Entities.Activities;
using Gatherly.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class DiscussionTopicConfiguration : IEntityTypeConfiguration<DiscussionTopic>
{
    public void Configure(EntityTypeBuilder<DiscussionTopic> builder)
    {
        builder.ConfigureAuditable();

        builder.Property(topic => topic.OwnerUserId)
            .IsRequired();

        builder.Property(topic => topic.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(topic => topic.Content)
            .IsRequired();

        builder.Property(topic => topic.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.HasIndex(topic => topic.Status);
        builder.HasIndex(topic => topic.EventId);
        builder.HasIndex(topic => topic.PlaceId);
        builder.HasIndex(topic => topic.ActivityId);
        builder.HasIndex(topic => topic.CategoryId);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(topic => topic.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Event>()
            .WithMany()
            .HasForeignKey(topic => topic.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Place>()
            .WithMany()
            .HasForeignKey(topic => topic.PlaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Activity>()
            .WithMany()
            .HasForeignKey(topic => topic.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(topic => topic.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
