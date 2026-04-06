namespace ECommerce.Models;
using System.ComponentModel.DataAnnotations;
public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Category name must be between 2 and 100 characters.")]
    public String? Name { get; set; }

    public virtual List<Product> Products { get; set; } = new();

}
