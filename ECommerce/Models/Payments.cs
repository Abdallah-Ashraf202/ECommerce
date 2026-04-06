namespace ECommerce.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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

    [Required(ErrorMessage = "Order is required.")]
    public int OrderId { get; set; }

    [Required(ErrorMessage = "Amount is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Payment method is required.")]
    [StringLength(50, ErrorMessage = "Payment method cannot exceed 50 characters.")]
    public String? PaymentMethod { get; set; }

    [Required]
    [EnumDataType(typeof(PaymentStatus), ErrorMessage = "Invalid payment status.")]
    public PaymentStatus Status { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime PaymentDate { get; set; }

    [StringLength(100, ErrorMessage = "Transaction ID cannot exceed 100 characters.")]
    public String? TransactionId { get; set; }

    [StringLength(500, ErrorMessage = "Gateway response cannot exceed 500 characters.")]
    public String? PaymentGatewayResponse { get; set; }

}
