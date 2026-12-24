namespace DataAccessLayer.Models;

public sealed class DashboardSummaryStatisticsModel
{
    public decimal TotalRevenue { get; set; }
    public decimal TotalOutstandingInvoices { get; set; }
    public int TotalActiveRepairs { get; set; }
    public int PendingApprovals { get; set; }
}
