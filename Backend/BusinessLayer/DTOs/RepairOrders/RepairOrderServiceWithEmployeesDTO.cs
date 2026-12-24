using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.RepairOrders
{
    public class RepairOrderServiceWithEmployeesDTO
    {
        public string ServiceName { get; set; }

        public decimal StandardLaborHours { get; set; }

        public List<RepairOrderServiceEmployeeDTO> Employees { get; set; } = new();
    }
}
