using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.CheckIns;

public class CheckInQueryDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than 0")]
    public int Page { get; set; } = 1;

    [Range(1, 200, ErrorMessage = "PageSize must be between 1 and 200")]
    public int PageSize { get; set; } = 20;

    public CheckInStatusEnum.enStatus? Status { get; set; }

    // 0 = appointment, 1 = walk-in
    public int? IntakeType { get; set; }

    public int? AdvisorId { get; set; }

    public DateTime? Date { get; set; }
}