namespace BusinessLayer.DTOs.Payrolls;

public sealed class PayrollStatisticsDTO
{
    public int ActivePersonnel { get; set; }
    public decimal TotalNetPayroll { get; set; }
    public int PaidCount { get; set; }
    public decimal Remaining { get; set; }
}
