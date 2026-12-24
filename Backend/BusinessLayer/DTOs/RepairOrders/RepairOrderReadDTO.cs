using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrders;

public class RepairOrderReadDTO
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = null!;
    public int VehicleInspectionId { get; set; }
    public decimal TotalPrice { get; set; }
    public RepairOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<RepairOrderPartReadDTO> Parts { get; set; } = new();
    public List<RepairOrderServiceReadDTO> Services { get; set; } = new();
}
