using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Enums
{
    public enum RepairOrderServiceEmployeeWorkStatus : byte
    {
        NotStarted = 1,
        InProgress = 2,
        Paused = 3,
        Completed = 4
    }
}
