namespace ECommerce.Controllers;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

[Route("api/[controller]")]
[ApiController]
public class PaymentsController : ControllerBase
{

    private readonly PaymentsService _paymentService;
    private readonly HttpClient _http;

    public PaymentsController(PaymentsService paymentService, HttpClient http)
    {
        _paymentService = paymentService;
        _http = http;
    }
    // GET: api/< CartsController>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Payment>>> GetAllPayments()
    {
        var Payments = await _paymentService.GetAllPaymentsAsync();
        return Ok(Payments);
    }


    // GET api/<CartsController>/5
    [Authorize(Roles = "Admin")] // Only Admins can access this endpoint
    [HttpGet("{id}")]
    public async Task<ActionResult<Payment>> GetById(int id)
    {
        var Payment = await _paymentService.GetById(id);
        return Ok(Payment);
    }

    // POST api/<CartsController>
    [HttpPost]
    public async Task<ActionResult> CreatePayment([FromBody] Payment payment)
    {
        var createdPayment = await _paymentService.CreatePaymentAsync(payment);
        return Ok(createdPayment);
    }

    // PUT api/<CartsController>/5
    [HttpPut]
    public async Task<ActionResult<Payment>> UpdatePaymentAsync([FromBody] Payment payment)
    {
        var UpdatedPayment = await _paymentService.UpdatePaymentAsync(payment);
        return Ok(UpdatedPayment);
    }

    // DELETE api/<CartsController>/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var PaymentExists = await _paymentService.DeletePaymentAsync(id);
        if (PaymentExists)
        {
            return Ok();
        }

        return NotFound();
    }

    [HttpPost("process")]
    public async Task<IActionResult> ProcessPayment([FromBody] ECommerce.DTOs.ProcessPaymentRequest request)
    {
        var result = await _paymentService.ProcessPayment(_http, request.OrderId);
        if (result != null)
        {
            return Ok(new 
            { 
                message = "Payment request initiated successfully", 
                transactionId = result.TransactionId 
            });
        }
        return BadRequest("Payment processing failed");
    }


    [HttpPost("webhook")]
    public async Task<IActionResult> HandleWebhook([FromBody] PaymentWebhook data)
    {
        // 🚨 WARNING: IN A REAL APP, YOU MUST VERIFY THE REQUEST SIGNATURE HERE!

        var payment = await _paymentService.HandleWebhook(data);

        if (payment != null)
        {
            return Ok($"payment updated with the status of : {payment.Status}");
        }
        else
        {
            // It's good practice to log if a webhook comes in for an unknown payment
            return NotFound("Payment not found.");
        }

        // return Ok(); // Always return 200 OK so the provider knows you got the message
    }



}

