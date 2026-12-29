using Gatherly.Domain.Entities.Activities;
using Gatherly.Domain.Entities.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class ActivityConfiguration : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.ConfigureAuditable();

        builder.Property(activity => activity.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(activity => activity.Description)
            .HasMaxLength(2000);

        builder.Property(activity => activity.CategoryId)
            .IsRequired();

        builder.Property(activity => activity.IsActive)
            .IsRequired();

        builder.HasIndex(activity => new { activity.CategoryId, activity.Name })
            .IsUnique();

        builder.HasIndex(activity => activity.IsActive);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(activity => activity.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
