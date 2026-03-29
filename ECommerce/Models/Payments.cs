namespace ECommerce.Models;

public enum PaymentStatus
{
    Pending,
    Completed,
    Cancelled,
    Failed
}

public class Payment
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public decimal Amount { get; set; }

    public String? PaymentMethod { get; set; }

    public PaymentStatus Status { get; set; }

    public DateTime PaymentDate { get; set; }

    public String? TransactionId { get; set; }

    public String? PaymentGatewayResponse { get; set; }

}
