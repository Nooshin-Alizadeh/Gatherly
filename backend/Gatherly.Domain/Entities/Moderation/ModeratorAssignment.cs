

using Gatherly.Domain.Entities.Common;

namespace Gatherly.Domain.Entities.Moderation
{

    public class ModeratorAssignment : AggregateRoot
    {
        public Guid ModeratorUserId { get; private set; }

        public Guid CategoryId { get; private set; }

        public string CountryCode { get; private set; } = string.Empty;

        public string? Region { get; private set; }

        public string? City { get; private set; }

        public Guid AssignedByUserId { get; private set; }

        public DateTimeOffset ? RevokedAtUtc { get; private set; }

        public Guid? RevokedByUserId { get; private set; }

        public string? RevocationReason { get; private set; }

        public bool IsActive => RevokedAtUtc == null;

        private ModeratorAssignment()
        {
        }

        public ModeratorAssignment(
            Guid moderatorUserId,
            Guid categoryId,
            string countryCode,
            Guid assignedByUserId,
            string? region = null,
            string? city = null)
        {
            ValidateId(moderatorUserId, nameof(moderatorUserId));
            ValidateId(categoryId, nameof(categoryId));
            ValidateId(assignedByUserId, nameof(assignedByUserId));

            ValidateLocation(countryCode, region, city);

            ModeratorUserId = moderatorUserId;
            CategoryId = categoryId;
            CountryCode = countryCode.Trim().ToUpperInvariant();
            Region = NormalizeOptional(region);
            City = NormalizeOptional(city);
            AssignedByUserId = assignedByUserId;

            SetCreatedBy(assignedByUserId);
        }

        public void Revoke(
            Guid revokedByUserId,
            string reason)
        {
            ValidateId(revokedByUserId, nameof(revokedByUserId));

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException(
                    "Revocation reason is required.",
                    nameof(reason));

            if (reason.Trim().Length > 1000)
                throw new ArgumentException(
                    "Revocation reason cannot exceed 1000 characters.",
                    nameof(reason));

            if (!IsActive)
                throw new InvalidOperationException(
                    "This moderator assignment has already been revoked.");

            RevokedAtUtc = DateTimeOffset .UtcNow;
            RevokedByUserId = revokedByUserId;
            RevocationReason = reason.Trim();

            MarkAsUpdated(revokedByUserId);
        }

        private static void ValidateId(Guid id, string parameterName)
        {
            if (id == Guid.Empty)
                throw new ArgumentException(
                    "ID cannot be empty.",
                    parameterName);
        }

        private static void ValidateLocation(
            string countryCode,
            string? region,
            string? city)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                throw new ArgumentException(
                    "Country code is required.",
                    nameof(countryCode));

            if (countryCode.Trim().Length != 2)
                throw new ArgumentException(
                    "Country code must be a two-letter ISO country code.",
                    nameof(countryCode));

            if (region?.Length > 100)
                throw new ArgumentException(
                    "Region cannot exceed 100 characters.",
                    nameof(region));

            if (city?.Length > 100)
                throw new ArgumentException(
                    "City cannot exceed 100 characters.",
                    nameof(city));

            if (!string.IsNullOrWhiteSpace(city) &&
                string.IsNullOrWhiteSpace(region))
            {
                throw new ArgumentException(
                    "A region is required when a city is specified.",
                    nameof(region));
            }
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }

}
