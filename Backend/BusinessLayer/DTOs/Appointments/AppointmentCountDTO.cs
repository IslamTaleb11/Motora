using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Appointments;

public class AppointmentCountDTO : IValidatableObject
{
    // Optional search term to match customer name or vehicle plate
    [StringLength(100, ErrorMessage = "SearchTerm must be 100 characters or fewer.")]
    public string? SearchTerm { get; set; }

    // Optional date filter (match appointment date only)
    public DateTime? Date { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // If search term provided ensure it's not only whitespace
        if (SearchTerm != null && string.IsNullOrWhiteSpace(SearchTerm))
        {
            yield return new ValidationResult("SearchTerm cannot be empty or whitespace.", new[] { nameof(SearchTerm) });
        }

        // If date provided, do not allow future dates
        if (Date.HasValue)
        {
            // Use local date comparison to match repository behavior
            if (Date.Value.Date > DateTime.Now.Date)
            {
                yield return new ValidationResult("Date cannot be in the future.", new[] { nameof(Date) });
            }
        }
    }
}
