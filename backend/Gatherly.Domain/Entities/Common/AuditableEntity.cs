using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Common
{

    public abstract class AuditableEntity : Entity
    {
        public DateTimeOffset CreatedAtUtc { get; protected set; }

        public Guid? CreatedByUserId { get; protected set; }

        public DateTimeOffset? UpdatedAtUtc { get; protected set; }

        public Guid? LastUpdatedByUserId { get; protected set; }

        protected AuditableEntity()
        {
            CreatedAtUtc = DateTimeOffset.UtcNow;
        }

        protected AuditableEntity(Guid id) : base(id)
        {
            CreatedAtUtc = DateTimeOffset.UtcNow;
        }

        protected void SetCreatedBy(Guid? userId)
        {
            CreatedByUserId = userId;
        }

        protected void MarkAsUpdated(Guid? userId)
        {
            UpdatedAtUtc = DateTimeOffset.UtcNow;
            LastUpdatedByUserId = userId;
        }
    }
    //public abstract class AuditableEntity : Entity
    //{
    //    public DateTime CreatedAtUtc { get; protected set; }

    //    public DateTime? UpdatedAtUtc { get; protected set; }

    //    protected AuditableEntity()
    //    {
    //        CreatedAtUtc = DateTime.UtcNow;
    //    }

    //    protected AuditableEntity(Guid id) : base(id)
    //    {
    //        CreatedAtUtc = DateTime.UtcNow;
    //    }

    //    protected void MarkAsUpdated()
    //    {
    //        UpdatedAtUtc = DateTime.UtcNow;
    //    }

    //}
}
