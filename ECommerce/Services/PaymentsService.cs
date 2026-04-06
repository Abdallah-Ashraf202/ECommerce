namespace ECommerce.Services;
using ECommerce.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;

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

    public async Task<Payment?> ProcessPayment(HttpClient _http, int orderId)
    {
        //var localTransactionId = Guid.NewGuid().ToString();
        var order = await _context.Orders.FindAsync(orderId);

        if (order == null)
            throw new Exception("Order not found");

        if (order.Status != OrderStatus.Pending)
            throw new Exception("Invalid order state(Not Pending)");

        var payment = new Payment
        {
            OrderId = orderId,
            Amount = order.TotalAmount,
            PaymentDate = DateTime.UtcNow,
            PaymentMethod = "Generic",
            Status = PaymentStatus.Pending,
            TransactionId = Guid.NewGuid().ToString()
        };

        var request = new HttpRequestMessage(HttpMethod.Post, _config["Payment:WebhookUrl"]);

        request.Content = new StringContent(JsonSerializer.Serialize(new
        {
            Amount = order.TotalAmount,
            currency = "USD",
            TransactionId = payment.TransactionId // Tell the provider your local ID
        }), Encoding.UTF8, "application/json");

        var response = await _http.SendAsync(request);
        // 3. Actually check if the provider accepted the request!
        if (!response.IsSuccessStatusCode)
        {
            payment.Status = PaymentStatus.Failed;
            // restore stock
            var orderItems = await _context.OrderItems.Where(oi => oi.OrderId == orderId).ToListAsync();
            foreach (var item in orderItems)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    product.Stock += item.Quantity;
                }
            }
            await _context.SaveChangesAsync();
            return null;
        }
        // order.Status = OrderStatus.Completed;
        payment.Status = PaymentStatus.Completed;

        _context.Payments.Add(payment);

        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task<Payment> HandleWebhook(PaymentWebhook data)
    {
        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.TransactionId == data.TransactionId);

        if (payment != null)
        {
            payment.Status = data.Status;
            await _context.SaveChangesAsync();
            return payment;
        }
        else
        {
            // It's good practice to log if a webhook comes in for an unknown payment
            return payment;
        }
    }

}

