using Gatherly.Domain.Entities.Discussions;
using Gatherly.Domain.Entities.Events;
using Gatherly.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ConfigureAuditable();

        builder.Property(comment => comment.AuthorUserId)
            .IsRequired();

        builder.Property(comment => comment.Content)
            .IsRequired();

        builder.Property(comment => comment.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(comment => comment.EventId);
        builder.HasIndex(comment => comment.DiscussionTopicId);
        builder.HasIndex(comment => comment.ParentCommentId);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(comment => comment.AuthorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Event>()
            .WithMany()
            .HasForeignKey(comment => comment.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<DiscussionTopic>()
            .WithMany()
            .HasForeignKey(comment => comment.DiscussionTopicId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Comment>()
            .WithMany()
            .HasForeignKey(comment => comment.ParentCommentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
