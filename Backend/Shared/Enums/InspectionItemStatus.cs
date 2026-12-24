using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Enums
{
    public class InspectionItemStatus
    {
        public enum enInspectionItemStatus
        {
            NotInspected = 1,
            Good = 2,
            NeedsAttention = 3,
            NeedsRepair = 4

        }
    }
}
