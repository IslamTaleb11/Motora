using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Services;

public class ServiceUpdateDTO
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Name is required.")]
    [StringLength(255, ErrorMessage = "Name cannot exceed 255 characters.")]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "Price must be zero or greater.")]
    public decimal Price { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "Standard labor hours must be zero or greater.")]
    public decimal StandardLaborHours { get; set; }
}
