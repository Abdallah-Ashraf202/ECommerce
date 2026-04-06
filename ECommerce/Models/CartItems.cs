namespace ECommerce.Models;

using System.ComponentModel.DataAnnotations;

public class CartItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Cart is required.")]
    public int CartId { get; set; }

    [Required(ErrorMessage = "Product is required.")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, 10000, ErrorMessage = "Quantity must be between 1 and 10,000.")]
    public int Quantity { get; set; }

    public virtual Cart? Cart { get; set; }
    public virtual Product? Product { get; set; }
}
