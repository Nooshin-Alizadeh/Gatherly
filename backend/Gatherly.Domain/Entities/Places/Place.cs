using Gatherly.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Places
{
    public class Place : AggregateRoot
    {
        public string Name { get; private set; } = string.Empty;

        public string AddressLine { get; private set; } = string.Empty;

        public string City { get; private set; } = string.Empty;

        public string? StateOrRegion { get; private set; }

        public string Country { get; private set; } = string.Empty;

        public string? PostalCode { get; private set; }

        public decimal? Latitude { get; private set; }

        public decimal? Longitude { get; private set; }

        public string? TimeZoneId { get; private set; }

        private Place()
        {
            // For EF Core
        }

        public Place(
            string name,
            string addressLine,
            string city,
            string country,
            Guid createdByUserId,
            string? stateOrRegion = null,
            string? postalCode = null,
            decimal? latitude = null,
            decimal? longitude = null,
            string? timeZoneId = null)
        {
            ValidateDetails(
                name, addressLine, city, country,
                latitude, longitude);

            if (createdByUserId == Guid.Empty)
                throw new ArgumentException("Creator ID cannot be empty.");

            Name = name.Trim();
            AddressLine = addressLine.Trim();
            City = city.Trim();
            Country = country.Trim();
            StateOrRegion = NormalizeOptional(stateOrRegion);
            PostalCode = NormalizeOptional(postalCode);
            Latitude = latitude;
            Longitude = longitude;
            TimeZoneId = NormalizeOptional(timeZoneId);

            SetCreatedBy(createdByUserId);
        }

        public void UpdateDetails(
            string name,
            string addressLine,
            string city,
            string country,
            Guid updatedByUserId,
            string? stateOrRegion = null,
            string? postalCode = null,
            decimal? latitude = null,
            decimal? longitude = null,
            string? timeZoneId = null)
        {
            if (updatedByUserId == Guid.Empty)
                throw new ArgumentException("Updated by user ID cannot be empty.");

            ValidateDetails(
                name, addressLine, city, country,
                latitude, longitude);

            Name = name.Trim();
            AddressLine = addressLine.Trim();
            City = city.Trim();
            Country = country.Trim();
            StateOrRegion = NormalizeOptional(stateOrRegion);
            PostalCode = NormalizeOptional(postalCode);
            Latitude = latitude;
            Longitude = longitude;
            TimeZoneId = NormalizeOptional(timeZoneId);

            MarkAsUpdated(updatedByUserId);
        }

        private static void ValidateDetails(
            string name,
            string addressLine,
            string city,
            string country,
            decimal? latitude,
            decimal? longitude)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
                throw new ArgumentException("Place name is required and cannot exceed 200 characters.");

            if (string.IsNullOrWhiteSpace(addressLine) || addressLine.Length > 300)
                throw new ArgumentException("Address is required and cannot exceed 300 characters.");

            if (string.IsNullOrWhiteSpace(city) || city.Length > 100)
                throw new ArgumentException("City is required and cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(country) || country.Length > 100)
                throw new ArgumentException("Country is required and cannot exceed 100 characters.");

            if (latitude.HasValue && (latitude < -90 || latitude > 90))
                throw new ArgumentOutOfRangeException(nameof(latitude));

            if (longitude.HasValue && (longitude < -180 || longitude > 180))
                throw new ArgumentOutOfRangeException(nameof(longitude));

            if (latitude.HasValue != longitude.HasValue)
                throw new ArgumentException("Latitude and longitude must be provided together.");
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }
}
