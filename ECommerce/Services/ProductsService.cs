using ECommerce.Models;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.Services;

public class ProductsService
{
    private readonly ECommerceContext _context;
    private readonly IConfiguration _config;

    public ProductsService(ECommerceContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<Product> GetProductByIdAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) throw new KeyNotFoundException($"Product with id {id} not found.");
        return product;
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        //return await _context.Users.ToListAsync();
        return await _context.Products.ToListAsync();
    }


    public async Task<Product?> GetById(int id)
    {
        return await _context.Products.FindAsync(id);
    }


    public async Task<Product> CreateProductAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }


    public async Task<Product> UpdateProductAsync(Product product)
    {
        //if (id != user.Id)
        //{
        //    return BadRequest();
        //}
        _context.Entry(product).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }


        return false;
    }





}