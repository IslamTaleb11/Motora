using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class RepairOrderServiceEmployeeModel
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
