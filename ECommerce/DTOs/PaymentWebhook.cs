namespace ECommerce.Models;

public class PaymentWebhook
{
    public string TransactionId { get; set; }
    public PaymentStatus Status { get; set; }
}
