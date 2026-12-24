namespace BusinessLayer.DTOs.Dashboard;

public class DashboardSummaryDTO
{
    public SummaryStatisticsDTO SummaryStatistics { get; set; } = new();
    public RepairOperationsStatisticsDTO RepairOperationsStatistics { get; set; } = new();
    public FinancialSummaryDTO FinancialSummary { get; set; } = new();
    public InventoryOverviewDTO InventoryOverview { get; set; } = new();
    public RequiresAttentionDTO RequiresAttention { get; set; } = new();
}
