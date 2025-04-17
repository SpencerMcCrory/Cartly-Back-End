namespace Cartly_Backend.Infrastructure.MSSQL.Models;

public class PaymentRequest
{
    public long Amount { get; set; }
    public string Currency { get; set; } = "usd";

}