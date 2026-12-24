namespace DataAccessLayer.Models;

public sealed class PayrollDetailsResultModel
{
    public List<PayrollDetailModel> Details { get; set; } = new();
    public int TotalCount { get; set; }
    public int PaidCount { get; set; }
    public int UnpaidCount { get; set; }
}
