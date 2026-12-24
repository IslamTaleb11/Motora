using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrderAmendments;

public sealed class RepairOrderAmendmentServiceEmployeeAssignmentDTO
{
    [Range(1, int.MaxValue)]
    public int AmendmentServiceId { get; set; }

    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }

    [EnumDataType(typeof(CompensationType))]
    public CompensationType CompensationType { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal CompensationRate { get; set; }

    [Range(typeof(decimal), "0", "9999999999.99")]
    public decimal AllocatedStandardLaborHours { get; set; }
}

public sealed class RepairOrderAmendmentServiceEmployeeReadDTO
{
    public int Id { get; set; }
    public int AmendmentServiceId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = null!;
    public CompensationType CompensationType { get; set; }
    public decimal CompensationRate { get; set; }
    public decimal AllocatedStandardLaborHours { get; set; }
    public RepairOrderServiceEmployeeWorkStatus WorkStatus { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class RepairOrderAmendmentServiceEmployeeWorkSessionDTO
{
    [Range(1, int.MaxValue)]
    public int AmendmentServiceEmployeeId { get; set; }

    [EnumDataType(typeof(RepairOrderServiceEmployeeWorkStatus))]
    public RepairOrderServiceEmployeeWorkStatus WorkStatus { get; set; }
}

public sealed class RepairOrderAmendmentServiceEmployeeWorkSessionReadDTO
{
    public int Id { get; set; }
    public int RepairOrderAmendmentServiceEmployeeId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public long ElapsedSeconds { get; set; }
    public int StartedById { get; set; }
    public int? EndedById { get; set; }
    public DateTime CreatedAt { get; set; }
}
