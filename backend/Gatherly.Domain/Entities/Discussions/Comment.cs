using Gatherly.Domain.Entities.Common;
using Gatherly.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Discussions
{

    public class Comment : AggregateRoot
    {
        public Guid AuthorUserId { get; private set; }

        //public Guid? EventId { get; private set; }

        public Guid? DiscussionTopicId { get; private set; }

        public Guid? ParentCommentId { get; private set; }

        public string Content { get; private set; } = string.Empty;

        public CommentStatus Status { get; private set; }

        private Comment()
        {
        }

        public Comment(
            Guid authorUserId,
            string content,
            //Guid? eventId = null,
            Guid? discussionTopicId = null,
            Guid? parentCommentId = null)
        {
            ValidateUserId(authorUserId);
            ValidateContent(content);
            //ValidateTarget(eventId, discussionTopicId);

            if (parentCommentId == Guid.Empty)
                throw new ArgumentException(
                    "Parent comment ID cannot be empty.",
                    nameof(parentCommentId));

            AuthorUserId = authorUserId;
            Content = content.Trim();

            //EventId = eventId;
            DiscussionTopicId = discussionTopicId;
            ParentCommentId = parentCommentId;

            Status = CommentStatus.Published;

            SetCreatedBy(authorUserId);
        }

        public void UpdateContent(
            string content,
            Guid updatedByUserId)
        {
            ValidateUserId(updatedByUserId);
            ValidateContent(content);

            if (updatedByUserId != AuthorUserId)
                throw new UnauthorizedAccessException(
                    "Only the comment author can edit this comment.");

            if (Status != CommentStatus.Published)
                throw new InvalidOperationException(
                    "Only published comments can be edited.");

            Content = content.Trim();

            MarkAsUpdated(updatedByUserId);
        }

        public void Delete(Guid deletedByUserId)
        {
            ValidateUserId(deletedByUserId);

            if (deletedByUserId != AuthorUserId)
                throw new UnauthorizedAccessException(
                    "Only the comment author can delete this comment.");

            if (Status == CommentStatus.Deleted)
                throw new InvalidOperationException(
                    "Comment is already deleted.");

            Status = CommentStatus.Deleted;

            MarkAsUpdated(deletedByUserId);
        }

        public void Hide(Guid moderatorUserId)
        {
            ValidateUserId(moderatorUserId);

            if (Status != CommentStatus.Published)
                throw new InvalidOperationException(
                    "Only published comments can be hidden.");

            Status = CommentStatus.Hidden;

            MarkAsUpdated(moderatorUserId);
        }

        public void Restore(Guid moderatorUserId)
        {
            ValidateUserId(moderatorUserId);

            if (Status != CommentStatus.Hidden)
                throw new InvalidOperationException(
                    "Only hidden comments can be restored.");

            Status = CommentStatus.Published;

            MarkAsUpdated(moderatorUserId);
        }

        private static void ValidateUserId(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException(
                    "User ID cannot be empty.",
                    nameof(userId));
        }

        private static void ValidateContent(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException(
                    "Comment content is required.",
                    nameof(content));

            if (content.Trim().Length > 5000)
                throw new ArgumentException(
                    "Comment content cannot exceed 5000 characters.",
                    nameof(content));
        }

        //private static void ValidateTarget(
        //    //Guid? eventId,
        //    Guid? discussionTopicId)
        //{
        //    //bool hasEvent = eventId.HasValue;
        //    bool hasDiscussion = discussionTopicId.HasValue;

        //    if (hasEvent == hasDiscussion)
        //        throw new ArgumentException(
        //            "A comment must belong to exactly one Event or Discussion Topic.");

        //    if (eventId == Guid.Empty || discussionTopicId == Guid.Empty)
        //        throw new ArgumentException(
        //            "Target ID cannot be empty.");
        //}
    }
}
