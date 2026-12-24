using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace BusinessLayer.DTOs.Appointments;

public class AppointmentCreateDTO : IValidatableObject
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "CustomerId must be greater than 0")]
    public int CustomerId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "VehicleId must be greater than 0")]
    public int VehicleId { get; set; }

    // Complaint ids associated with the appointment (at least one required)
    [Required]
    [MinLength(1, ErrorMessage = "At least one ComplainId must be provided")]
    public List<int> ComplainIds { get; set; } = new List<int>();

    [Required(ErrorMessage = "DateTime is required and must be in the future.")]
    public DateTime DateTime { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Consider DateTime.Now as the baseline for "future". If you prefer UTC, switch to DateTime.UtcNow.
        if (DateTime <= DateTime.UtcNow)
        {
            yield return new ValidationResult("The appointment date and time must be in the future.", new[] { nameof(DateTime) });
        }
    }
}
