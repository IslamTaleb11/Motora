using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class RepairOrderServiceWithEmployeesModel
    {
        public string ServiceName { get; set; }

        public decimal StandardLaborHours { get; set; }

        public List<RepairOrderServiceEmployeeModel> Employees { get; set; } = new();
    }
}
