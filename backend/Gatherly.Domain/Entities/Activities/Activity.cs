using Gatherly.Domain.Entities.Common;

namespace Gatherly.Domain.Entities.Activities;

public class Activity : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid CategoryId { get; private set; }

    public bool IsActive { get; private set; }

    private Activity()
    {
    }

    public Activity(
        string name,
        string? description,
        Guid categoryId,
        Guid createdByUserId)
    {
        ValidateName(name);
        ValidateCategoryId(categoryId);

        if (createdByUserId == Guid.Empty)
            throw new ArgumentException(
                "Creator ID cannot be empty.",
                nameof(createdByUserId));

        Name = name.Trim();
        Description = NormalizeDescription(description);
        CategoryId = categoryId;
        IsActive = true;

        SetCreatedBy(createdByUserId);
    }

    public void UpdateDetails(
        string name,
        string? description,
        Guid categoryId,
        Guid updatedByUserId)
    {
        ValidateName(name);
        ValidateCategoryId(categoryId);

        if (updatedByUserId == Guid.Empty)
            throw new ArgumentException(
                "Updater ID cannot be empty.",
                nameof(updatedByUserId));

        Name = name.Trim();
        Description = NormalizeDescription(description);
        CategoryId = categoryId;

        MarkAsUpdated(updatedByUserId);
    }

    public void Activate(Guid updatedByUserId)
    {
        ValidateUserId(updatedByUserId);

        IsActive = true;
        MarkAsUpdated(updatedByUserId);
    }

    public void Deactivate(Guid updatedByUserId)
    {
        ValidateUserId(updatedByUserId);

        IsActive = false;
        MarkAsUpdated(updatedByUserId);
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Activity name is required.",
                nameof(name));

        if (name.Trim().Length > 150)
            throw new ArgumentException(
                "Activity name cannot exceed 150 characters.",
                nameof(name));
    }

    private static void ValidateCategoryId(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException(
                "Category ID cannot be empty.",
                nameof(categoryId));
    }

    private static void ValidateUserId(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "User ID cannot be empty.",
                nameof(userId));
    }

    private static string? NormalizeDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return null;

        description = description.Trim();

        if (description.Length > 2000)
            throw new ArgumentException(
                "Description cannot exceed 2000 characters.",
                nameof(description));

        return description;
    }
}
/*
 Sports
 ├── Hiking
 ├── Cycling
 └── Swimming

Arts
 ├── Photography
 ├── Painting
 └── Music
*/
/*
Place ───────────────┐
Event ───────────────┼── DiscussionTopic ─── Comments
Activity ────────────┘
 */