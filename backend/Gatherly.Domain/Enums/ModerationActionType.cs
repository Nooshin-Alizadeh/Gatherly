using System;
using System.Collections.Generic;
using System.Text;

namespace Gatherly.Domain.Enums
{
    public enum ModerationActionType
    {
        Hide = 1,
        Restore = 2,
        Delete = 3,
        Lock = 4,
        Unlock = 5,
        WarnUser = 6,
        SuspendUser = 7,
        ReinstateUser = 8,
        RejectOrganizer = 9,
        ApproveOrganizer = 10
    }
}
