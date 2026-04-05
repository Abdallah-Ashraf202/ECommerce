namespace ECommerce.Services;
using ECommerce.Models;
using Microsoft.EntityFrameworkCore;


public class OrdersService
{
    private readonly ECommerceContext _context;
    private readonly IConfiguration _config;

    public OrdersService(ECommerceContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<Order> GetOrderByIdAsync(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null) throw new KeyNotFoundException($"Order with id {id} not found.");
        return order;
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        //return await _context.Users.ToListAsync();
        return await _context.Orders.ToListAsync();
    }


    public async Task<Order?> GetById(int id)
    {
        return await _context.Orders.FindAsync(id);
    }


    public async Task<Order> CreateOrderAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }


    public async Task<Order> UpdateOrderAsync(Order order)
    {
        //if (id != user.Id)
        //{
        //    return BadRequest();
        //}
        _context.Entry(order).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<bool> DeleteOrderAsync(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order != null)
        {
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }


        return false;
    }

    public async Task<Order> CreateOrder(int userId)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
        
        if (cart == null) throw new KeyNotFoundException($"Cart for user {userId} not found.");

        if (cart.CartItems.Count == 0)
            throw new Exception("Cart is empty");

        decimal total = 0;

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            OrderItems = new List<OrderItem>()
        };

        foreach (var item in cart.CartItems)
        {
            var product = item.Product;

            // Validate stock AGAIN
            if (product.Stock < item.Quantity)
                throw new Exception($"Product {product.Name} out of stock");

            // Capture price snapshot
            var orderItem = new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                PriceAtPurchase = product.Price
            };

            total += product.Price * item.Quantity;

            // Reduce stock HERE (not in cart!)
            product.Stock -= item.Quantity;

            order.OrderItems.Add(orderItem);
        }

        order.TotalAmount = total;

        _context.Orders.Add(order);

        // Clear cart after checkout
        _context.CartItems.RemoveRange(cart.CartItems);

        await _context.SaveChangesAsync();
        return order;
    }



}

