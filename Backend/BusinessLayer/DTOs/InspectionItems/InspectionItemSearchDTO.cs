using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.InspectionItems;

public class InspectionItemSearchDTO : InspectionItemQueryDTO
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "SearchTerm is required.")]
    public string SearchTerm { get; set; } = string.Empty;
}
