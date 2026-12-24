using Gatherly.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Users
{

    public class OrganizerProfile : AggregateRoot
    {
        public Guid OwnerUserId { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        public string? WebsiteUrl { get; private set; }

        public string? ContactEmail { get; private set; }

        private OrganizerProfile()
        {
            // For EF Core
        }

        public OrganizerProfile(
            Guid ownerUserId,
            string name,
            string? description = null,
            string? websiteUrl = null,
            string? contactEmail = null)
        {
            ValidateDetails(name, description, websiteUrl, contactEmail);

            if (ownerUserId == Guid.Empty)
                throw new ArgumentException("Owner user ID cannot be empty.");

            OwnerUserId = ownerUserId;
            Name = name.Trim();
            Description = NormalizeOptional(description);
            WebsiteUrl = NormalizeOptional(websiteUrl);
            ContactEmail = NormalizeOptional(contactEmail);

            SetCreatedBy(ownerUserId);
        }

        public void UpdateDetails(
            string name,
            string? description,
            string? websiteUrl,
            string? contactEmail,
            Guid updatedByUserId)
        {
            //if (updatedByUserId != OwnerUserId)
            //    throw new InvalidOperationException(
            //        "Only the organizer owner can update these details.");

            ValidateDetails(name, description, websiteUrl, contactEmail);

            Name = name.Trim();
            Description = NormalizeOptional(description);
            WebsiteUrl = NormalizeOptional(websiteUrl);
            ContactEmail = NormalizeOptional(contactEmail);

            MarkAsUpdated(updatedByUserId);
        }

        private static void ValidateDetails(
            string name,
            string? description,
            string? websiteUrl,
            string? contactEmail)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 200)
                throw new ArgumentException(
                    "Organizer name is required and cannot exceed 200 characters.");

            if (description?.Length > 2000)
                throw new ArgumentException(
                    "Description cannot exceed 2000 characters.");

            if (websiteUrl?.Length > 500)
                throw new ArgumentException(
                    "Website URL cannot exceed 500 characters.");

            if (contactEmail?.Length > 254)
                throw new ArgumentException(
                    "Contact email cannot exceed 254 characters.");
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }
}
