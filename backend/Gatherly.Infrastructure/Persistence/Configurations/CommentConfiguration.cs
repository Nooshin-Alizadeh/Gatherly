
using Gatherly.Domain.Entities.Discussions;
using Gatherly.Domain.Entities.Users;
using Gatherly.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        //builder.ToTable("Comments");
        builder.ToTable("Comments", table =>
        {
            table.HasCheckConstraint(
                "CK_Comments_ValidStatus",
                "[Status] IN (1, 2, 3)");

            table.HasCheckConstraint(
                "CK_Comments_NoSelfParent",
                "[ParentCommentId] IS NULL OR [ParentCommentId] <> [Id]");
        });
        builder.HasAlternateKey(c => new
        {
            c.DiscussionTopicId,
            c.Id
        });


        builder.ConfigureAuditable();

        builder.Property(comment => comment.AuthorUserId)
            .IsRequired();

        builder.Property(comment => comment.Content)
            .IsRequired()
            .HasMaxLength(5000);
        builder.Property(comment => comment.DiscussionTopicId)
            .IsRequired();

        builder.Property(comment => comment.ParentCommentId)
            .IsRequired(false);

        builder.Property(comment => comment.Status)
            .HasConversion<int>()
            .IsRequired();


        builder.HasOne<UserProfile>()
                    .WithMany()
                    .HasForeignKey(comment => comment.AuthorUserId)
                    .OnDelete(DeleteBehavior.Restrict);

        // Discussion relationship
        builder.HasOne<DiscussionTopic>()
            .WithMany()
            .HasForeignKey(comment => comment.DiscussionTopicId)
            .OnDelete(DeleteBehavior.Restrict);

        // Parent comment relationship
        //builder.HasOne<Comment>()
        //    .WithMany()
        //    .HasForeignKey(comment => comment.ParentCommentId)
        //    .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Comment>()
    .WithMany()
    .HasForeignKey(c => new
    {
        c.DiscussionTopicId,
        c.ParentCommentId
    })
    .HasPrincipalKey(c => new
    {
        c.DiscussionTopicId,
        c.Id
    })
    .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        //builder.HasIndex(comment => comment.EventId);
        //builder.HasIndex(comment => comment.DiscussionTopicId);
        //builder.HasIndex(comment => comment.ParentCommentId);

        builder.HasIndex(comment => new
        {
            comment.DiscussionTopicId,
            comment.CreatedAtUtc
        });

        builder.HasIndex(comment => comment.ParentCommentId);

        builder.HasIndex(comment => comment.AuthorUserId);

        builder.HasIndex(comment => new
        {
            comment.DiscussionTopicId,
            comment.Status
        });

        builder.HasOne<ApplicationUser>()
    .WithMany()
    .HasForeignKey(c => c.AuthorUserId)
    .OnDelete(DeleteBehavior.Restrict);


    }
}
