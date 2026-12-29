using Gatherly.Domain.Entities.Places;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class PlaceConfiguration : IEntityTypeConfiguration<Place>
{
    public void Configure(EntityTypeBuilder<Place> builder)
    {
        // Table
        //builder.ToTable("Places");
        builder.ToTable("Places", table =>
        {
            table.HasCheckConstraint(
                "CK_Places_Latitude_Range",
                "[Latitude] IS NULL OR ([Latitude] >= -90 AND [Latitude] <= 90)");

            table.HasCheckConstraint(
                "CK_Places_Longitude_Range",
                "[Longitude] IS NULL OR ([Longitude] >= -180 AND [Longitude] <= 180)");

            table.HasCheckConstraint(
                "CK_Places_Coordinates_Paired",
                "([Latitude] IS NULL AND [Longitude] IS NULL) OR " +
                "([Latitude] IS NOT NULL AND [Longitude] IS NOT NULL)");
        });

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
        builder.Property(place => place.TimeZoneId)
            .HasMaxLength(100);//A place's local time depends on its timezone, not the server's timezone.

        // Geographic coordinates
        //provides sufficient precision for our initial location search requirements.

        builder.Property(place => place.Latitude)
            .HasPrecision(10, 7);
        //.HasPrecision(9, 6);

        builder.Property(place => place.Longitude)
            .HasPrecision(10, 7);
        //.HasPrecision(9, 6);


        // Indexes
        builder.HasIndex(p => p.Name);


        builder.HasIndex(place => new { place.City, place.Country });

        //builder.HasIndex(p => new
        //{
        //    p.Latitude,
        //    p.Longitude
        //});

    }
}
