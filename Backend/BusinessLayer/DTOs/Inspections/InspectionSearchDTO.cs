using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Inspections;

/// <summary>
/// Query parameters for the vehicle inspection search endpoint.
/// </summary>
public class InspectionSearchDTO : InspectionQueryDTO
{
    [Required(ErrorMessage = "SearchTerm is required")]
    public string? SearchTerm { get; set; }

    public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var result in base.Validate(validationContext))
        {
            yield return result;
        }

        if (SearchTerm != null && string.IsNullOrWhiteSpace(SearchTerm))
        {
            yield return new ValidationResult(
                "SearchTerm cannot be empty or whitespace.",
                new[] { nameof(SearchTerm) });
        }
    }
}
