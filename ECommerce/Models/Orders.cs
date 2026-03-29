namespace ECommerce.Models;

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
    public int UserId { get; set; }
    public DateTime OrderDate { get; set; }
    public Decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public virtual User? User { get; set; }
    public virtual List<OrderItem> OrderItems { get; set; } = new();
    public virtual Payment? Payment { get; set; }

}
