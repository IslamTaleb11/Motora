namespace BusinessLayer.DTOs.RepairOrderServiceEmployeeAdditionalHours;

public sealed class RepairOrderServiceEmployeeAdditionalHoursStatisticsDTO
{
    public int PendingRequests { get; set; }
    public int ApprovedRequests { get; set; }
    public int PartiallyApprovedRequests { get; set; }
    public int RejectedRequests { get; set; }
    public decimal ApprovedAdditionalHours { get; set; }
}
