using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Appointments;

public class AppointmentQueryDTO
{
    // Query: /api/appointments?status=1&date=2026-10-18&page=1&pageSize=20
    [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than 0.")]
    public int Page { get; set; } = 1;

    [Range(1, 200, ErrorMessage = "PageSize must be between 1 and 200.")]
    public int PageSize { get; set; } = 20;

    public Shared.Enums.AppointmentStatusEnum.enStatus? Status { get; set; }

    // Optional date filter - if provided controller/repository will match by date
    public DateTime? Date { get; set; }

    // (Inactive appointments are included by default)

}
