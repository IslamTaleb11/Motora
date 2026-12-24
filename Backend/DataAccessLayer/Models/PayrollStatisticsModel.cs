namespace DataAccessLayer.Models;

public sealed class PayrollStatisticsModel
{
    public int ActivePersonnel { get; set; }
    public decimal TotalNetPayroll { get; set; }
    public int PaidCount { get; set; }
    public decimal Remaining { get; set; }
}
