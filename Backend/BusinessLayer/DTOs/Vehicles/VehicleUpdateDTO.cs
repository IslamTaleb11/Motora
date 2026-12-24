using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Vehicles
{
    public class VehicleUpdateDTO
    {
        [Required(ErrorMessage = "Company is required")]
        [Range(1, int.MaxValue, ErrorMessage = "CompanyId must be greater than 0")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Model is required")]
        [Range(1, int.MaxValue, ErrorMessage = "ModelId must be greater than 0")]
        public int ModelId { get; set; }

        [Required(ErrorMessage = "PlateNumber is required")]
        [StringLength(50, ErrorMessage = "PlateNumber can't be longer than 50 characters")]
        public string PlateNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Year is required")]
        [Range(1900, 2100, ErrorMessage = "Year must be a valid year")]
        public short Year { get; set; }

        [Required(ErrorMessage = "Mileage is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Mileage must be >= 0")]
        public int Mileage { get; set; }

        [Required(ErrorMessage = "FuelTypeIds is required")]
        [MinLength(1, ErrorMessage = "At least one FuelTypeId must be supplied")]
        public List<int> FuelTypeIds { get; set; } = new List<int>();

        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "OwnersIds is required")]
        [MinLength(1, ErrorMessage = "At least one OwnerId must be supplied")]
        public List<int> OwnersIds { get; set; } = new List<int>();
    }
}
