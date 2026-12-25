using Gatherly.Domain.Entities.Places;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class PlaceConfiguration : IEntityTypeConfiguration<Place>
{
    public void Configure(EntityTypeBuilder<Place> builder)
    {
        builder.ConfigureAuditable();

        builder.Property(place => place.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(place => place.AddressLine)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(place => place.City)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(place => place.StateOrRegion)
            .HasMaxLength(100);

        builder.Property(place => place.Country)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(place => place.PostalCode)
            .HasMaxLength(20);

        builder.Property(place => place.Latitude)
            .HasPrecision(9, 6);

        builder.Property(place => place.Longitude)
            .HasPrecision(9, 6);

        builder.Property(place => place.TimeZoneId)
            .HasMaxLength(100);

        builder.HasIndex(place => new { place.City, place.Country });
    }
}
