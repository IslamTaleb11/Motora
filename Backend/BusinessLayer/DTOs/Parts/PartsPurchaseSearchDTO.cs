using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.Parts;

public class PartsPurchaseSearchDTO : PartsPurchaseQueryDTO
{
    [Required(AllowEmptyStrings = false)]
    public string SearchTerm { get; set; } = string.Empty;

    public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var result in base.Validate(validationContext))
            yield return result;
        if (string.IsNullOrWhiteSpace(SearchTerm))
            yield return new ValidationResult("SearchTerm is required.", [nameof(SearchTerm)]);
    }
}
