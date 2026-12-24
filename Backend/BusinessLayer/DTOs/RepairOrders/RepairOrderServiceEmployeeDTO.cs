using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.RepairOrders
{
    public class RepairOrderServiceEmployeeDTO
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public int CompensationType { get; set; }
        public decimal CompensationRate { get; set; }
        public decimal AllocatedHours { get; set; }
        public byte WorkingStatus { get; set; }
        public decimal WorkingDuration { get; set; }
    }
}
