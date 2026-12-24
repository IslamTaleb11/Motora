using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace BusinessLayer.DTOs.Appointments;

public class AppointmentSearchDTO : IValidatableObject
{
    [StringLength(100, ErrorMessage = "SearchTerm must be 100 characters or fewer.")]
    public string? SearchTerm { get; set; }

    public Shared.Enums.AppointmentStatusEnum.enStatus? Status { get; set; }

    public DateTime? Date { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than 0.")]
    public int Page { get; set; } = 1;

    [Range(1, 200, ErrorMessage = "PageSize must be between 1 and 200.")]
    public int PageSize { get; set; } = 20;

    // (Inactive appointments are included by default)

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SearchTerm != null && string.IsNullOrWhiteSpace(SearchTerm))
        {
            yield return new ValidationResult("SearchTerm cannot be empty or whitespace.", new[] { nameof(SearchTerm) });
        }
    }
}
