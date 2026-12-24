using Gatherly.Domain.Entities.Common;
using Gatherly.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Organizers
{
    public class OrganizerVerificationRequest : AggregateRoot
    {
        public Guid OrganizerProfileId { get; private set; }

        public Guid SubmittedByUserId { get; private set; }

        public OrganizerVerificationStatus Status { get; private set; }

        public string? EvidenceDescription { get; private set; }

        public string? EvidenceStorageKey { get; private set; }

        public Guid? ReviewedByUserId { get; private set; }

        public DateTimeOffset ? ReviewedAtUtc { get; private set; }

        public string? ReviewNotes { get; private set; }

        private OrganizerVerificationRequest()
        {
            // For EF Core
        }

        public OrganizerVerificationRequest(
            Guid organizerProfileId,
            Guid submittedByUserId,
            string? evidenceDescription = null,
            string? evidenceStorageKey = null)
        {
            if (organizerProfileId == Guid.Empty)
                throw new ArgumentException("Organizer profile ID cannot be empty.");

            if (submittedByUserId == Guid.Empty)
                throw new ArgumentException("Submitter ID cannot be empty.");

            ValidateEvidence(evidenceDescription, evidenceStorageKey);

            OrganizerProfileId = organizerProfileId;
            SubmittedByUserId = submittedByUserId;
            EvidenceDescription = NormalizeOptional(evidenceDescription);
            EvidenceStorageKey = NormalizeOptional(evidenceStorageKey);

            Status = OrganizerVerificationStatus.Pending;

            SetCreatedBy(submittedByUserId);
        }

        public void Approve(Guid reviewerUserId, string? reviewNotes = null)
        {

            EnsurePending();

            ValidateReviewer(reviewerUserId);
            ValidateReviewNotes(reviewNotes);

            Status = OrganizerVerificationStatus.Approved;
            ReviewedByUserId = reviewerUserId;
            ReviewedAtUtc = DateTimeOffset .UtcNow;
            ReviewNotes = NormalizeOptional(reviewNotes);

            MarkAsUpdated(reviewerUserId);
        }

        public void Reject(Guid reviewerUserId, string reviewNotes)
        {
            EnsurePending();

            ValidateReviewer(reviewerUserId);

            if (string.IsNullOrWhiteSpace(reviewNotes))
                throw new ArgumentException("Rejection reason is required.");

            ValidateReviewNotes(reviewNotes);

            Status = OrganizerVerificationStatus.Rejected;
            ReviewedByUserId = reviewerUserId;
            ReviewedAtUtc = DateTimeOffset .UtcNow;
            ReviewNotes = reviewNotes.Trim();

            MarkAsUpdated(reviewerUserId);
        }

        public void Revoke(Guid reviewerUserId, string reason)
        {
            if (Status != OrganizerVerificationStatus.Approved)
                throw new InvalidOperationException(
                    "Only approved verification can be revoked.");

            ValidateReviewer(reviewerUserId);

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Revocation reason is required.");

            ValidateReviewNotes(reason);

            Status = OrganizerVerificationStatus.Revoked;
            ReviewedByUserId = reviewerUserId;
            ReviewedAtUtc = DateTimeOffset .UtcNow;
            ReviewNotes = reason.Trim();

            MarkAsUpdated(reviewerUserId);
        }

        private void EnsurePending()
        {
            if (Status != OrganizerVerificationStatus.Pending)
                throw new InvalidOperationException(
                    "Only pending requests can be reviewed.");
        }

        private void ValidateReviewer(Guid reviewerUserId)
        {
            if (reviewerUserId == Guid.Empty)
                throw new ArgumentException("Reviewer ID cannot be empty.");
            //if (reviewerUserId == Guid.Empty)
            //    throw new ArgumentException(
            //        "Reviewer ID cannot be empty.",
            //        nameof(reviewerUserId));

            if (reviewerUserId == SubmittedByUserId)
                throw new UnauthorizedAccessException(
                    "Users cannot review their own verification requests.");
        }

        private static void ValidateEvidence(
            string? description,
            string? storageKey)
        {
            if (description?.Length > 2000)
                throw new ArgumentException(
                    "Evidence description cannot exceed 2000 characters.");

            if (storageKey?.Length > 500)
                throw new ArgumentException(
                    "Evidence storage key cannot exceed 500 characters.");
        }

        private static void ValidateReviewNotes(string? notes)
        {
            if (notes?.Length > 2000)
                throw new ArgumentException(
                    "Review notes cannot exceed 2000 characters.");
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
        //private void ValidateReviewer(Guid reviewerUserId)
        //{
        //    if (reviewerUserId == Guid.Empty)
        //        throw new ArgumentException(
        //            "Reviewer ID cannot be empty.",
        //            nameof(reviewerUserId));

        //    if (reviewerUserId == SubmittedByUserId)
        //        throw new UnauthorizedAccessException(
        //            "Users cannot review their own verification requests.");
        //}
    }
}
