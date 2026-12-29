using Gatherly.Domain.Entities.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gatherly.Infrastructure.Persistence.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        // Table

        //builder.ToTable("Categories");

        builder.ConfigureAuditable();

        builder.Property(category => category.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(category => category.Description)
            .HasMaxLength(500);

        //builder.HasIndex(category => category.Name)
        //    .IsUnique();
        builder.Property(c => c.ParentCategoryId)
           .IsRequired(false);

        builder.ToTable("Categories", table =>
        {
            table.HasCheckConstraint(
                "CK_Categories_NoSelfParent",
                "[ParentCategoryId] IS NULL OR [ParentCategoryId] <> [Id]");
        });

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(category => category.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(c => c.ParentCategoryId);

        builder.HasIndex(c => new
        {
            c.ParentCategoryId,
            c.IsActive
        });
    }
}
