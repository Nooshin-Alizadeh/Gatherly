using Gatherly.Domain.Entities.Common;
using Gatherly.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Moderation
{

    public class ContentReport : AggregateRoot
    {
        public Guid ReporterUserId { get; private set; }

        public ReportTargetType TargetType { get; private set; }

        public Guid TargetId { get; private set; }

        public string Reason { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        public ReportStatus Status { get; private set; }

        public Guid? AssignedModeratorUserId { get; private set; }

        public Guid? ResolvedByUserId { get; private set; }

        public DateTimeOffset ? ResolvedAtUtc { get; private set; }

        public string? ResolutionNotes { get; private set; }

        private ContentReport()
        {
        }

        public ContentReport(
            Guid reporterUserId,
            ReportTargetType targetType,
            Guid targetId,
            string reason,
            string? description = null)
        {
            ValidateId(reporterUserId, nameof(reporterUserId));
            ValidateId(targetId, nameof(targetId));
            ValidateReason(reason);
            ValidateDescription(description);

            if (!Enum.IsDefined(targetType))
                throw new ArgumentOutOfRangeException(nameof(targetType));

            ReporterUserId = reporterUserId;
            TargetType = targetType;
            TargetId = targetId;
            Reason = reason.Trim();
            Description = NormalizeOptional(description);

            Status = ReportStatus.Pending;

            SetCreatedBy(reporterUserId);
        }

        public void AssignToModerator(Guid moderatorUserId)
        {
            ValidateId(moderatorUserId, nameof(moderatorUserId));

            if (Status is ReportStatus.Resolved or ReportStatus.Dismissed)
                throw new InvalidOperationException(
                    "A completed report cannot be assigned.");

            AssignedModeratorUserId = moderatorUserId;
            Status = ReportStatus.UnderReview;

            MarkAsUpdated(moderatorUserId);
        }

        public void Resolve(
            Guid moderatorUserId,
            string? resolutionNotes = null)
        {
            ValidateId(moderatorUserId, nameof(moderatorUserId));
            ValidateResolutionNotes(resolutionNotes);

            if (Status != ReportStatus.UnderReview)
                throw new InvalidOperationException(
                    "Only reports under review can be resolved.");

            if (AssignedModeratorUserId != moderatorUserId)
                throw new UnauthorizedAccessException(
                    "Only the assigned moderator can resolve this report.");

            Status = ReportStatus.Resolved;
            ResolvedByUserId = moderatorUserId;
            ResolvedAtUtc = DateTimeOffset .UtcNow;
            ResolutionNotes = NormalizeOptional(resolutionNotes);

            MarkAsUpdated(moderatorUserId);
        }

        public void Dismiss(
            Guid moderatorUserId,
            string? resolutionNotes = null)
        {
            ValidateId(moderatorUserId, nameof(moderatorUserId));
            ValidateResolutionNotes(resolutionNotes);

            if (Status != ReportStatus.UnderReview)
                throw new InvalidOperationException(
                    "Only reports under review can be dismissed.");

            if (AssignedModeratorUserId != moderatorUserId)
                throw new UnauthorizedAccessException(
                    "Only the assigned moderator can dismiss this report.");

            Status = ReportStatus.Dismissed;
            ResolvedByUserId = moderatorUserId;
            ResolvedAtUtc = DateTimeOffset .UtcNow;
            ResolutionNotes = NormalizeOptional(resolutionNotes);

            MarkAsUpdated(moderatorUserId);
        }

        private static void ValidateId(Guid id, string parameterName)
        {
            if (id == Guid.Empty)
                throw new ArgumentException(
                    "ID cannot be empty.", parameterName);
        }

        private static void ValidateReason(string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException(
                    "Report reason is required.", nameof(reason));

            if (reason.Trim().Length > 200)
                throw new ArgumentException(
                    "Report reason cannot exceed 200 characters.",
                    nameof(reason));
        }

        private static void ValidateDescription(string? description)
        {
            if (description?.Length > 2000)
                throw new ArgumentException(
                    "Description cannot exceed 2000 characters.",
                    nameof(description));
        }

        private static void ValidateResolutionNotes(string? notes)
        {
            if (notes?.Length > 2000)
                throw new ArgumentException(
                    "Resolution notes cannot exceed 2000 characters.",
                    nameof(notes));
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }

}
