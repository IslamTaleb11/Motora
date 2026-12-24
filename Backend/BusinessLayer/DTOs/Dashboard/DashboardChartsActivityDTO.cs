namespace BusinessLayer.DTOs.Dashboard;

public class DashboardChartsActivityDTO
{
    public RevenueChartDTO RevenueChart { get; set; } = new();
    public List<RecentActivityDTO> RecentActivities { get; set; } = new();
}
