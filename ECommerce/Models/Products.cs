namespace ECommerce.Models;

public class Product
{
    public int Id { get; set; }

    public required String Name { get; set; }

    public required String Description { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public int CategoryId { get; set; } // Foreign Key

    public virtual Category? Category { get; set; }

}
