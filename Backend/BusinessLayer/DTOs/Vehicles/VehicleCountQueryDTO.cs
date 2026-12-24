using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Vehicles
{
    public class VehicleCountQueryDTO
    {
        [StringLength(255, ErrorMessage = "Make must be at most 255 characters.")]
        public string? Make { get; set; }

        [StringLength(255, ErrorMessage = "VehicleType must be at most 255 characters.")]
        public string? VehicleType { get; set; }

        [StringLength(255, ErrorMessage = "FuelType must be at most 255 characters.")]
        public string? FuelType { get; set; }

        [StringLength(255, ErrorMessage = "SearchTerm must be at most 255 characters.")]
        public string? SearchTerm { get; set; }
    }
}
