using Gatherly.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Categories
{
    public class Category : AggregateRoot
    {
        public string Name { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        public Guid? ParentCategoryId { get; private set; }

        public bool IsActive { get; private set; }

        private Category()
        {
            // For EF Core
        }

        public Category(
            string name,
            Guid createdByUserId,
            string? description = null,
            Guid? parentCategoryId = null)
        {
            ValidateDetails(name, description, parentCategoryId);

            if (createdByUserId == Guid.Empty)
                throw new ArgumentException("Creator ID cannot be empty.");

            Name = name.Trim();
            Description = NormalizeOptional(description);
            ParentCategoryId = parentCategoryId;
            IsActive = true;

            SetCreatedBy(createdByUserId);
        }

        public void UpdateDetails(
            string name,
            string? description,
            Guid? parentCategoryId,
            Guid updatedByUserId)
        {
            if (updatedByUserId == Guid.Empty)
                throw new ArgumentException("Updated by user ID cannot be empty.");

            ValidateDetails(name, description, parentCategoryId);

            Name = name.Trim();
            Description = NormalizeOptional(description);
            ParentCategoryId = parentCategoryId;

            MarkAsUpdated(updatedByUserId);
        }

        public void Activate(Guid updatedByUserId)
        {
            if (updatedByUserId == Guid.Empty)
                throw new ArgumentException("Updated by user ID cannot be empty.");

            if (IsActive)
                return;

            IsActive = true;
            MarkAsUpdated(updatedByUserId);
        }

        public void Deactivate(Guid updatedByUserId)
        {
            if (updatedByUserId == Guid.Empty)
                throw new ArgumentException("Updated by user ID cannot be empty.");

            if (!IsActive)
                return;

            IsActive = false;
            MarkAsUpdated(updatedByUserId);
        }

        private static void ValidateDetails(
            string name,
            string? description,
            Guid? parentCategoryId)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
                throw new ArgumentException("Category name is required and cannot exceed 100 characters.");

            if (description?.Length > 500)
                throw new ArgumentException("Description cannot exceed 500 characters.");

            if (parentCategoryId == Guid.Empty)
                throw new ArgumentException("Parent category ID cannot be empty.");

            // A category cannot be its own parent.
            // Longer circular hierarchies require application-level validation.
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }
}
