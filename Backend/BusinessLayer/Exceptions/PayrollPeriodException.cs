namespace BusinessLayer.Exceptions;

public sealed class PayrollPeriodException : Exception
{
    public PayrollPeriodException(string message) : base(message)
    {
    }
}
