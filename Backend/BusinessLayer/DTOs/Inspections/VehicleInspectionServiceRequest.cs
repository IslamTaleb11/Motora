using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Inspections
{
    public class VehicleInspectionServiceRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid inspection service.")]
        public int VehicleInspectionServiceId { get; set; }
    }
}