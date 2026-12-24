using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.StockMovements;

public class StockMovementSearchDTO : StockMovementQueryDTO
{
    [Required(ErrorMessage = "SearchTerm is required.")]
    public string? SearchTerm { get; set; }

    public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var result in base.Validate(validationContext))
            yield return result;

        if (SearchTerm != null && string.IsNullOrWhiteSpace(SearchTerm))
        {
            yield return new ValidationResult(
                "SearchTerm cannot be empty or whitespace.",
                [nameof(SearchTerm)]);
        }
    }
}
