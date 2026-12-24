using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrders;

public class RepairOrderListDTO
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = null!;
    public string CustomerName { get; set; } = null!;
    public string CustomerPhone { get; set; } = null!;
    public string VehiclePlateNumber { get; set; } = null!;
    public string VehicleCompanyName { get; set; } = null!;
    public string VehicleModelName { get; set; } = null!;
    public int VehicleInspectionId { get; set; }
    public RepairOrderStatus Status { get; set; }
    public bool IsCompleted { get; set; }
    public int? InvoiceId { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<RepairOrderPartReadDTO> Parts { get; set; } = new();
    public List<RepairOrderServiceReadDTO> Services { get; set; } = new();
    public List<RepairOrderDamageImageReadDTO> DamageImages { get; set; } = new();
}
