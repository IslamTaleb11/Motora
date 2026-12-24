using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.RepairOrderAmendments;

public sealed class RepairOrderAmendmentServiceCreateDTO
{
    [Range(1, int.MaxValue)]
    public int ServiceId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

public sealed class RepairOrderAmendmentPartCreateDTO
{
    [Range(1, int.MaxValue)]
    public int PartId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

public sealed class RepairOrderAmendmentServiceReadDTO
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public List<RepairOrderAmendmentServiceEmployeeReadDTO> Employees { get; set; } = new();
}

public sealed class RepairOrderAmendmentPartReadDTO
{
    public int Id { get; set; }
    public int PartId { get; set; }
    public string PartName { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}
