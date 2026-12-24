namespace DataAccessLayer.Models;

public sealed class DashboardFinancialSummaryModel
{
    public decimal TotalPaymentsReceived { get; set; }
    public decimal OutstandingCustomerInvoices { get; set; }
    public decimal TotalEmployeePayroll { get; set; }
    public decimal RemainingEmployeePayroll { get; set; }
}
