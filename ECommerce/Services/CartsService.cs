namespace ECommerce.Services;
using ECommerce.Models;
using Microsoft.EntityFrameworkCore;


public class CartsService
{
    private readonly ECommerceContext _context;
    private readonly IConfiguration _config;

    public CartsService(ECommerceContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }




    public async Task<Cart> GetCartByIdAsync(int id)
    {
        var cart = await _context.Carts.FindAsync(id);
        if (cart == null) throw new KeyNotFoundException($"Cart with id {id} not found.");
        return cart;
    }

    public async Task<IEnumerable<Cart>> GetAllCartsAsync()
    {
        //return await _context.Users.ToListAsync();
        return await _context.Carts.ToListAsync();
    }


    public async Task<Cart?> GetById(int id)
    {
        return await _context.Carts.FindAsync(id);
    }


    public async Task<Cart> CreateCartAsync(Cart cart)
    {
        _context.Carts.Add(cart);
        await _context.SaveChangesAsync();
        return cart;
    }


    public async Task<Cart> UpdateCartAsync(Cart cart)
    {
        //if (id != user.Id)
        //{
        //    return BadRequest();
        //}
        _context.Entry(cart).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return cart;
    }

    public async Task<bool> DeleteCartAsync(int id)
    {
        var cart = await _context.Carts.FindAsync(id);
        if (cart != null)
        {
            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();
            return true;
        }


        return false;
    }


    public async Task<Cart> GetOrCreateCartByUserId(int userId)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new Cart { UserId = userId, CartItems = new List<CartItem>() };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
        }

        return cart;
    }

    public async Task<Cart> AddToCart(int userId, CartItem cartItem)
    {
        if (cartItem == null) throw new ArgumentNullException(nameof(cartItem));

        var cart = await GetOrCreateCartByUserId(userId);

        if (cart.CartItems.Any(ci => ci.ProductId == cartItem.ProductId))
        {
            // If the product is already in the cart, update the quantity
            var existingItem = cart.CartItems.First(ci => ci.ProductId == cartItem.ProductId);
            existingItem.Quantity += cartItem.Quantity;
        }
        else
        {
            // Otherwise, add the new item to the cart
            cartItem.CartId = cart.Id; // Ensure the CartId is correctly linked
            _context.CartItems.Add(cartItem);
        }

        await _context.SaveChangesAsync();
        return cart;
    }

    public async Task<bool> RemoveFromCart(int cartItemId)
    {
        var cartItem = await _context.CartItems.FindAsync(cartItemId);
        if (cartItem != null)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<bool> CheckStockBool(int productId, int quantity)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product != null)
        {
            return product.Stock >= quantity;
        }
        return false;
    }

    public async Task<int> CheckStockNumber(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product != null)
        {
            return product.Stock;
        }
        return 0;
    }

    public async Task<Cart> ClearCart(int cartId)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.Id == cartId);
        if (cart == null) throw new KeyNotFoundException($"Cart with id {cartId} not found.");
        _context.CartItems.RemoveRange(cart.CartItems);
        await _context.SaveChangesAsync();
        return cart;
    }
    public async Task<Cart> GetCartWithDetails(int cartId)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.Id == cartId);
        if (cart == null) throw new KeyNotFoundException($"Cart with id {cartId} not found.");
        return cart;
    }


}
