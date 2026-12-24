using Gatherly.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Users
{
    public class UserProfile : AggregateRoot
    {
        public string DisplayName { get; private set; } = string.Empty;

        public string? Bio { get; private set; }

        public string? AvatarStorageKey { get; private set; }

        private UserProfile()
        {
            // For EF Core
        }

        public UserProfile(
            Guid userId,
            string displayName)
            : base(userId)
        {
            ValidateDisplayName(displayName);

            DisplayName = displayName.Trim();

            // The profile is created for this user.
            SetCreatedBy(userId);
        }

        public void UpdateProfile(
            string displayName,
            string? bio,
            string? avatarStorageKey,
            Guid updatedByUserId)
        {
            ValidateDisplayName(displayName);

            if (updatedByUserId == Guid.Empty)
                throw new ArgumentException("Updated by user ID cannot be empty.");

            if (bio?.Length > 500)
                throw new ArgumentException("Bio cannot exceed 500 characters.");

            if (avatarStorageKey?.Length > 500)
                throw new ArgumentException("Avatar storage key cannot exceed 500 characters.");

            DisplayName = displayName.Trim();
            Bio = NormalizeOptional(bio);
            AvatarStorageKey = NormalizeOptional(avatarStorageKey);

            MarkAsUpdated(updatedByUserId);
        }

        private static void ValidateDisplayName(string displayName)
        {
            if (string.IsNullOrWhiteSpace(displayName))
                throw new ArgumentException("Display name is required.");

            if (displayName.Trim().Length > 100)
                throw new ArgumentException("Display name cannot exceed 100 characters.");
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }
}
