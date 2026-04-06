namespace ECommerce.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public enum OrderStatus
{
    Pending,
    Completed,
    Failed,
    Cancelled
}
public class Order
{
    public int Id { get; set; }

    [Required(ErrorMessage = "User is required.")]
    public int UserId { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime OrderDate { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be greater than 0.")]
    [Column(TypeName = "decimal(18,2)")]
    public Decimal TotalAmount { get; set; }

    [Required]
    [EnumDataType(typeof(OrderStatus), ErrorMessage = "Invalid order status.")]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public virtual User? User { get; set; }
    public virtual List<OrderItem> OrderItems { get; set; } = new();
    public virtual Payment? Payment { get; set; }

}
