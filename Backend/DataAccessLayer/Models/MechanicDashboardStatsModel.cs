using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class MechanicDashboardStatsModel
    {
        public int TotalAssignedRepairOrders { get; set; }
        public int TotalRepairOrdersInProgress { get; set; }
        public int TotalPendingTasks { get; set; }
        public int TotalCompletedRepairOrdersToday { get; set; }
    }
}
