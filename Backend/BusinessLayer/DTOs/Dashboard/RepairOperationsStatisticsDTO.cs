namespace BusinessLayer.DTOs.Dashboard;

public class RepairOperationsStatisticsDTO
{
    public int AwaitingApprovalCount { get; set; }
    public int AcceptedAwaitingWorkCount { get; set; }
    public int InProgressCount { get; set; }
    public int CompletedCount { get; set; }
    public int VehiclesCheckedCount { get; set; }
    public int VehiclesAwaitingDeliveryCount { get; set; }
}
