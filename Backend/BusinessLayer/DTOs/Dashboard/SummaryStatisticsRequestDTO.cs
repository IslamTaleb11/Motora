using Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Dashboard
{
    public class SummaryStatisticsRequestDTO : IValidatableObject
    {
        [Required(ErrorMessage = "Date range type is required.")]
        [EnumDataType(typeof(DashboardDateTimeType),
            ErrorMessage = "Invalid date range type.")]
        public DashboardDateTimeType Type { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (Type == DashboardDateTimeType.Custom)
            {
                if (StartDate == null)
                    yield return new ValidationResult(
                        "Start date is required for a custom range.",
                        new[] { nameof(StartDate) });

                if (EndDate == null)
                    yield return new ValidationResult(
                        "End date is required for a custom range.",
                        new[] { nameof(EndDate) });

                if (StartDate.HasValue && EndDate.HasValue &&
                    StartDate > EndDate)
                {
                    yield return new ValidationResult(
                        "Start date cannot be after end date.",
                        new[] { nameof(StartDate), nameof(EndDate) });
                }
            }
        }
    }
}
