using Gatherly.Domain.Entities.Common;
using Gatherly.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Discussions
{

    public class DiscussionTopic : AggregateRoot
    {
        //public Guid CreatedByUserId { get; private set; }

        public Guid OwnerUserId { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public string Content { get; private set; } = string.Empty;

        public Guid? EventId { get; private set; }

        public Guid? CategoryId { get; private set; }

        public DiscussionStatus Status { get; private set; }

        private DiscussionTopic()
        {
            // For EF Core
        }

        public DiscussionTopic(
            Guid createdByUserId,
            string title,
            string content,
            Guid? eventId = null,
            Guid? categoryId = null)
        {
            ValidateDetails(title, content);

            if (createdByUserId == Guid.Empty)
                throw new ArgumentException("Creator ID cannot be empty.");

            ValidateOptionalId(eventId, nameof(eventId));
            ValidateOptionalId(categoryId, nameof(categoryId));

            OwnerUserId = createdByUserId;
            SetCreatedBy(createdByUserId);

            Title = title.Trim();
            Content = content.Trim();
            EventId = eventId;
            CategoryId = categoryId;

            Status = DiscussionStatus.Published;
            //CreatedByUserId = createdByUserId;
            //SetCreatedBy(createdByUserId);
        }

        public void UpdateContent(
            string title,
            string content,
            Guid updatedByUserId)
        {
            if (updatedByUserId != OwnerUserId)
                throw new InvalidOperationException(
                    "Only the discussion owner can update this topic.");

            if (Status == DiscussionStatus.Deleted ||
                Status == DiscussionStatus.Locked)
            {
                throw new InvalidOperationException(
                    "This discussion cannot be edited.");
            }

            ValidateDetails(title, content);

            Title = title.Trim();
            Content = content.Trim();

            MarkAsUpdated(updatedByUserId);
        }

        public void Hide(Guid moderatorUserId)
        {
            EnsureModeratorId(moderatorUserId);

            if (Status != DiscussionStatus.Published)
                throw new InvalidOperationException(
                    "Only published discussions can be hidden.");

            Status = DiscussionStatus.Hidden;

            MarkAsUpdated(moderatorUserId);
        }

        public void Lock(Guid moderatorUserId)
        {
            EnsureModeratorId(moderatorUserId);

            if (Status != DiscussionStatus.Published)
                throw new InvalidOperationException(
                    "Only published discussions can be locked.");

            Status = DiscussionStatus.Locked;

            MarkAsUpdated(moderatorUserId);
        }

        public void Delete(Guid actorUserId)
        {
            if (actorUserId == Guid.Empty)
                throw new ArgumentException("Actor ID cannot be empty.");

            if (Status == DiscussionStatus.Deleted)
                throw new InvalidOperationException(
                    "Discussion is already deleted.");

            if (actorUserId != CreatedByUserId)
                throw new InvalidOperationException(
                    "Only the discussion owner can delete this topic.");

            Status = DiscussionStatus.Deleted;

            MarkAsUpdated(actorUserId);
        }

        private static void ValidateDetails(
            string title,
            string content)
        {
            if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 200)
                throw new ArgumentException(
                    "Title is required and cannot exceed 200 characters.");

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Content is required.");

            if (content.Length > 10000)
                throw new ArgumentException(
                    "Content cannot exceed 10000 characters.");
        }

        private static void ValidateOptionalId(Guid? id, string parameterName)
        {
            if (id == Guid.Empty)
                throw new ArgumentException(
                    $"{parameterName} cannot be an empty GUID.",
                    parameterName);
        }

        private static void EnsureModeratorId(Guid moderatorUserId)
        {
            if (moderatorUserId == Guid.Empty)
                throw new ArgumentException("Moderator ID cannot be empty.");
        }
    }
}
