namespace BusinessLayer.DTOs.RepairOrders;

public class RepairOrderStatisticsDTO
{
    public int TotalOrders { get; set; }
    public int ApprovalPending { get; set; }
    public int Accepted { get; set; }
    public int Rejected { get; set; }
    public int Cancelled { get; set; }
}
