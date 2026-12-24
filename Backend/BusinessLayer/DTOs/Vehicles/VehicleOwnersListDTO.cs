using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Vehicles
{
    public class VehicleOwnersListDTO
    {
        public int OwnerId { get; set; }
        public string FullName { get; set; } = string.Empty;
    }
}
