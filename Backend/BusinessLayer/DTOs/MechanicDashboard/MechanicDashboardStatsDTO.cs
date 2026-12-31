using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.MechanicDashboard
{
    public class MechanicDashboardStatsDTO
    {
        public int TotalAssignedRepairOrders { get; set; }
        public int TotalRepairOrdersInProgress { get; set; }
        public int TotalPendingTasks { get; set; }
        public int TotalCompletedRepairOrdersToday { get; set; }
    }
}
