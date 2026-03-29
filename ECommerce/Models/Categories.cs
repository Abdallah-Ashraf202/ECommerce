namespace ECommerce.Models;
public class Category
{
    public int Id { get; set; }

    public String? Name { get; set; }
    public virtual List<Product> Products { get; set; } = new();

}
