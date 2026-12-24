using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Services;

public class ServiceSearchDTO : ServiceQueryDTO
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "SearchTerm is required.")]
    public string SearchTerm { get; set; } = string.Empty;
}
