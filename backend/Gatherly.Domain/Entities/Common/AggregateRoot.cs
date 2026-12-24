using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Entities.Common
{
    public abstract class AggregateRoot : Entity
    {
        protected AggregateRoot()
        {
        }

        protected AggregateRoot(Guid id) : base(id)
        {
        }

    }
}
