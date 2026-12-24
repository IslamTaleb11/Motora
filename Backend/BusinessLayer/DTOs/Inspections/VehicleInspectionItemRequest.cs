using System.ComponentModel.DataAnnotations;
using static Shared.Enums.InspectionItemStatus;

namespace BusinessLayer.DTOs.Inspections
{
    public class VehicleInspectionItemRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid inspection item.")]
        public int InspectionItemId { get; set; }

        [EnumDataType(typeof(enInspectionItemStatus), ErrorMessage = "Invalid inspection item status.")]
        public enInspectionItemStatus Status { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }
    }
}