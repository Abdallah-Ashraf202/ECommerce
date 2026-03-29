namespace ECommerce.Services;
using ECommerce.Models;
using Microsoft.EntityFrameworkCore;


public class PaymentsService
{
    private readonly ECommerceContext _context;
    private readonly IConfiguration _config;

    public PaymentsService(ECommerceContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }




    public async Task<Payment> GetPaymentByIdAsync(int id)
    {
        var payment = await _context.Payments.FindAsync(id);
        if (payment == null) throw new KeyNotFoundException($"Payment with id {id} not found.");
        return payment;
    }

    public async Task<IEnumerable<Payment>> GetAllPaymentsAsync()
    {
        //return await _context.Users.ToListAsync();
        return await _context.Payments.ToListAsync();
    }


    public async Task<Payment?> GetById(int id)
    {
        return await _context.Payments.FindAsync(id);
    }


    public async Task<Payment> CreatePaymentAsync(Payment payment)
    {
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
        return payment;
    }


    public async Task<Payment> UpdatePaymentAsync(Payment payment)
    {
        //if (id != user.Id)
        //{
        //    return BadRequest();
        //}
        _context.Entry(payment).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task<bool> DeletePaymentAsync(int id)
    {
        var payment = await _context.Payments.FindAsync(id);
        if (payment != null)
        {
            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
            return true;
        }


        return false;
    }

    public async Task ProcessPayment(int orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);

        if (order == null)
            throw new Exception("Order not found");

        if (order.Status != OrderStatus.Pending)
            throw new Exception("Invalid order state(Not Pending)");

        // simulate external API call
        var paymentSuccess = true;

        var payment = new Payment
        {
            OrderId = orderId,
            Amount = order.TotalAmount,
            PaymentDate = DateTime.UtcNow,
            Status = paymentSuccess ? PaymentStatus.Completed : PaymentStatus.Failed,
            TransactionId = Guid.NewGuid().ToString()
        };

        if (paymentSuccess)
        {
            order.Status = OrderStatus.Completed;
        }
        else
        {
            order.Status = OrderStatus.Failed;

            // 🔴 optional: restore stock
        }

        _context.Payments.Add(payment);

        await _context.SaveChangesAsync();
    }

}

