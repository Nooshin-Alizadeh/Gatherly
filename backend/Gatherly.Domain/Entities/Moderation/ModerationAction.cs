using Gatherly.Domain.Entities.Common;
using Gatherly.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Moderation
{

    public class ModerationAction : Entity
    {
        public Guid ModeratorUserId { get; private set; }

        public ReportTargetType TargetType { get; private set; }

        public Guid TargetId { get; private set; }

        public ModerationActionType ActionType { get; private set; }

        public Guid? ContentReportId { get; private set; }

        public string Reason { get; private set; } = string.Empty;

        public DateTimeOffset  OccurredAtUtc { get; private set; }

        private ModerationAction()
        {
        }

        public ModerationAction(
            Guid moderatorUserId,
            ReportTargetType targetType,
            Guid targetId,
            ModerationActionType actionType,
            string reason,
            Guid? contentReportId = null)
        {
            ValidateId(moderatorUserId, nameof(moderatorUserId));
            ValidateId(targetId, nameof(targetId));

            if (contentReportId == Guid.Empty)
                throw new ArgumentException(
                    "Content report ID cannot be empty.",
                    nameof(contentReportId));

            if (!Enum.IsDefined(targetType))
                throw new ArgumentOutOfRangeException(nameof(targetType));

            if (!Enum.IsDefined(actionType))
                throw new ArgumentOutOfRangeException(nameof(actionType));

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException(
                    "Reason is required.", nameof(reason));

            if (reason.Trim().Length > 2000)
                throw new ArgumentException(
                    "Reason cannot exceed 2000 characters.",
                    nameof(reason));

            ModeratorUserId = moderatorUserId;
            TargetType = targetType;
            TargetId = targetId;
            ActionType = actionType;
            ContentReportId = contentReportId;
            Reason = reason.Trim();
            OccurredAtUtc = DateTimeOffset .UtcNow;
        }

        private static void ValidateId(Guid id, string parameterName)
        {
            if (id == Guid.Empty)
                throw new ArgumentException(
                    "ID cannot be empty.", parameterName);
        }
    }

}
