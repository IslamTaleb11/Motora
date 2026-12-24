namespace BusinessLayer.DTOs.PaymentMethods;

public class PaymentMethodStatisticsDTO
{
    public int TotalPaymentMethods { get; set; }
    public int ActivePaymentMethods { get; set; }
    public int InactivePaymentMethods { get; set; }
}
