using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class VehicleListPagedModel
    {
        public int Id { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        public short Year { get; set; }
        public int Mileage { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public List<string> FuelTypeNames { get; set; } = new List<string>();
        public string VehicleType { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? LastVisit { get; set; }
        public bool IsActive { get; set; }
        public List<string> Owners { get; set; } = new List<string>();
    }
}
