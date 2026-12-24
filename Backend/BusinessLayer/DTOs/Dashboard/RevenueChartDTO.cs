namespace BusinessLayer.DTOs.Dashboard
{
    public class RevenueChartDTO
    {
        public List<RevenueChartItemDTO> Items { get; set; } = new(); 
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
