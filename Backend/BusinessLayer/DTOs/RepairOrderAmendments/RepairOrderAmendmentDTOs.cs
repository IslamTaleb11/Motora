using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrderAmendments;

public sealed class RepairOrderAmendmentCreateDTO
{
    [Range(1, int.MaxValue)]
    public int RepairOrderId { get; set; }

    [EnumDataType(typeof(RepairOrderAmendmentReason))]
    public RepairOrderAmendmentReason Reason { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public List<RepairOrderAmendmentServiceCreateDTO> Services { get; set; } = new();
    public List<RepairOrderAmendmentPartCreateDTO> Parts { get; set; } = new();
}

public sealed class RepairOrderAmendmentUpdateDTO
{
    [EnumDataType(typeof(RepairOrderAmendmentReason))]
    public RepairOrderAmendmentReason Reason { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public List<RepairOrderAmendmentServiceCreateDTO> Services { get; set; } = new();
    public List<RepairOrderAmendmentPartCreateDTO> Parts { get; set; } = new();
}

public sealed class RepairOrderAmendmentReadDTO
{
    public int Id { get; set; }
    public int RepairOrderId { get; set; }
    public RepairOrderAmendmentReason Reason { get; set; }
    public string? Notes { get; set; }
    public decimal TotalAmount { get; set; }
    public RepairOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<RepairOrderAmendmentServiceReadDTO> Services { get; set; } = new();
    public List<RepairOrderAmendmentPartReadDTO> Parts { get; set; } = new();
}

public sealed class RepairOrderAmendmentStatusUpdateDTO
{
    [EnumDataType(typeof(RepairOrderStatus))]
    public RepairOrderStatus Status { get; set; }
}
