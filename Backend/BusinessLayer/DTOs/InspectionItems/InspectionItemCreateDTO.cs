using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.InspectionItems;

public class InspectionItemCreateDTO
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Name is required.")]
    [StringLength(255, ErrorMessage = "Name cannot exceed 255 characters.")]
    public string Name { get; set; } = string.Empty;
}
