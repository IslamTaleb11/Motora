using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Inspections
{
    public class VehicleInspectionPartRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid inspection part.")]
        public int InspectionPartId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public int Quantity { get; set; }
    }
}