namespace ECommerce.Services;
using ECommerce.Models;
using Microsoft.EntityFrameworkCore;


public class CategoryService
{
    private readonly ECommerceContext _context;
    private readonly IConfiguration _config;

    public CategoryService(ECommerceContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<Category> GetCategoryByIdAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) throw new KeyNotFoundException($"Category with id {id} not found.");
        return category;
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        //return await _context.Users.ToListAsync();
        return await _context.Categories.ToListAsync();
    }


    public async Task<Category?> GetById(int id)
    {
        return await _context.Categories.FindAsync(id);
    }


    public async Task<Category> CreateCategoryAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }


    public async Task<Category> UpdateCategoryAsync(Category category)
    {
        //if (id != user.Id)
        //{
        //    return BadRequest();
        //}
        _context.Entry(category).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category != null)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }


        return false;
    }





}

