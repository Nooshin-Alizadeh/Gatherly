
using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Enums
{
    public enum EventStatus
    {
        Draft = 1,
        Published = 2,
        Hidden = 3,
        Cancelled = 4,
        Completed = 5,
        Deleted = 6
    }
}
/*
 
 The status values correspond to:
Value	EventStatus
1	Draft
2	Published
3	Hidden
4	Cancelled
5	Completed
6	Deleted*/