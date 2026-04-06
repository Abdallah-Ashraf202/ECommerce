namespace ECommerce.Models;

using System.ComponentModel.DataAnnotations;

public class Cart
{
    public int Id { get; set; }

    [Required(ErrorMessage = "User is required.")]
    public int UserId { get; set; }

    public virtual User? User { get; set; }
    public virtual List<CartItem> CartItems { get; set; } = new();
}
