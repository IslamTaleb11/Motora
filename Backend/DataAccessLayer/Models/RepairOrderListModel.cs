namespace DataAccessLayer.Models;

public class RepairOrderListModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = null!;
    public string CustomerFirstName { get; set; } = null!;
    public string CustomerLastName { get; set; } = null!;
    public string CustomerPhone { get; set; } = null!;
    public string VehiclePlateNumber { get; set; } = null!;
    public string VehicleCompanyName { get; set; } = null!;
    public string VehicleModelName { get; set; } = null!;
    public int VehicleInspectionId { get; set; }
    public byte Status { get; set; }
    public bool IsCompleted { get; set; }
    public int? InvoiceId { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<RepairOrderPartListModel> Parts { get; set; } = new();
    public List<RepairOrderServiceListModel> Services { get; set; } = new();
    public List<RepairOrderDamageImageListModel> DamageImages { get; set; } = new();
}
