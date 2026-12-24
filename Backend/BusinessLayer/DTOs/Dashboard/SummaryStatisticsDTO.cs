namespace BusinessLayer.DTOs.Dashboard;

public class SummaryStatisticsDTO
{
    public decimal TotalRevenue { get; set; }
    public decimal TotalOutstandingInvoices { get; set; }
    public int TotalActiveRepairs { get; set; }
    public int PendingApprovals { get; set; }
}
