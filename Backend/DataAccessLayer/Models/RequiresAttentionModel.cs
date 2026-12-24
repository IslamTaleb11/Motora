namespace DataAccessLayer.Models;

public sealed class RequiresAttentionModel
{
    public int RepairOrdersAwaitingCustomerApprovalCount { get; set; }
    public int UnpaidCustomerInvoicesCount { get; set; }
    public int VehiclesReadyForDeliveryCount { get; set; }
    public int TotalRequiresAttentionCount { get; set; }
}
