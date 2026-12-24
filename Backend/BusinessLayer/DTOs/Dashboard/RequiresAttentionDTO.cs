namespace BusinessLayer.DTOs.Dashboard;

public class RequiresAttentionDTO
{
    public int RepairOrdersAwaitingCustomerApprovalCount { get; set; }
    public int UnpaidCustomerInvoicesCount { get; set; }
    public int VehiclesReadyForDeliveryCount { get; set; }
    public int TotalRequiresAttentionCount { get; set; }
}
