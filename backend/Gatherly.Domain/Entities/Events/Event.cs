using Gatherly.Domain.Entities.Categories;
using Gatherly.Domain.Entities.Common;
using Gatherly.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Events
{
    public class Event : AggregateRoot
    {
        public string Title { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        public EventStatus Status { get; private set; }

        public DateTimeOffset StartsAtUtc { get; private set; }

        public DateTimeOffset EndsAtUtc { get; private set; }
        public Guid CategoryId { get; private set; }
        public Guid OrganizerProfileId { get; private set; }

        public Guid? PlaceId { get; private set; }

        private Event()
        {
            // For EF Core
        }

        public Event(
    string title,
    string description,
    DateTimeOffset  startsAtUtc,
    DateTimeOffset  endsAtUtc,
    Guid organizerProfileId,
    Guid categoryId,
    Guid createdByUserId,
    Guid? placeId = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Event title is required.", nameof(title));

            if (title.Length > 200)
                throw new ArgumentException("Event title cannot exceed 200 characters.", nameof(title));

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Event description is required.", nameof(description));

            if (endsAtUtc <= startsAtUtc)
                throw new ArgumentException("Event end time must be after its start time.");

            if (organizerProfileId == Guid.Empty)
                throw new ArgumentException("Organizer profile ID cannot be empty.", nameof(organizerProfileId));

            if (placeId == Guid.Empty)
                throw new ArgumentException("Place ID cannot be empty.", nameof(placeId));

            if (createdByUserId == Guid.Empty)
                throw new ArgumentException("Creator user ID cannot be empty.", nameof(createdByUserId));

            if (categoryId == Guid.Empty)
                throw new ArgumentException(
                    "Category ID cannot be empty.",
                    nameof(categoryId));

            Title = title.Trim();
            Description = description.Trim();
            StartsAtUtc = startsAtUtc.ToUniversalTime();
            EndsAtUtc = endsAtUtc.ToUniversalTime();
            OrganizerProfileId = organizerProfileId;
            PlaceId = placeId;

            Status = EventStatus.Draft;
            CategoryId = categoryId;
            SetCreatedBy(createdByUserId);
        }

        public void UpdateDetails(
            string title,
            string description,
            DateTimeOffset  startsAtUtc,
            DateTimeOffset  endsAtUtc,
            Guid categoryId,
            Guid updatedByUserId)
        {
            if (Status == EventStatus.Deleted)
                throw new InvalidOperationException("Deleted events cannot be updated.");

            if (Status == EventStatus.Cancelled)
                throw new InvalidOperationException("Cancelled events cannot be updated.");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Event title is required.", nameof(title));

            if (title.Length > 200)
                throw new ArgumentException("Event title cannot exceed 200 characters.", nameof(title));

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Event description is required.", nameof(description));

            if (endsAtUtc <= startsAtUtc)
                throw new ArgumentException("Event end time must be after its start time.");

            if (updatedByUserId == Guid.Empty)
                throw new ArgumentException("Updated by user ID cannot be empty.", nameof(updatedByUserId));
            if (categoryId == Guid.Empty)
                throw new ArgumentException(
                    "Category ID cannot be empty.",
                    nameof(categoryId));

            Title = title.Trim();
            Description = description.Trim();
            StartsAtUtc = startsAtUtc.ToUniversalTime();
            EndsAtUtc = endsAtUtc.ToUniversalTime();
            CategoryId = categoryId;

            MarkAsUpdated(updatedByUserId);
        }

        public void Publish(Guid updatedByUserId)
        {
            if (Status != EventStatus.Draft)
                throw new InvalidOperationException("Only draft events can be published.");

            if (updatedByUserId == Guid.Empty)
                throw new ArgumentException("Updated by user ID cannot be empty.", nameof(updatedByUserId));

            Status = EventStatus.Published;
            MarkAsUpdated(updatedByUserId);
        }

        public void Hide(Guid updatedByUserId)
        {
            if (Status != EventStatus.Published)
                throw new InvalidOperationException("Only published events can be hidden.");

            if (updatedByUserId == Guid.Empty)
                throw new ArgumentException("Updated by user ID cannot be empty.", nameof(updatedByUserId));

            Status = EventStatus.Hidden;
            MarkAsUpdated(updatedByUserId);
        }

        public void Cancel(Guid updatedByUserId)
        {
            if (Status != EventStatus.Published && Status != EventStatus.Hidden)
                throw new InvalidOperationException("Only published or hidden events can be cancelled.");

            if (updatedByUserId == Guid.Empty)
                throw new ArgumentException("Updated by user ID cannot be empty.", nameof(updatedByUserId));

            Status = EventStatus.Cancelled;
            MarkAsUpdated(updatedByUserId);
        }

        public void Complete(Guid updatedByUserId)
        {
            if (Status != EventStatus.Published)
                throw new InvalidOperationException("Only published events can be completed.");

            if (updatedByUserId == Guid.Empty)
                throw new ArgumentException("Updated by user ID cannot be empty.", nameof(updatedByUserId));

            Status = EventStatus.Completed;
            MarkAsUpdated(updatedByUserId);
        }
    }
}
