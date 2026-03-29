namespace ECommerce.Controllers;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

[Route("api/[controller]")]
[ApiController]
public class PaymentsController : ControllerBase
{

    private readonly PaymentsService _paymentService;

    public PaymentsController(PaymentsService paymentService)
    {
        _paymentService = paymentService;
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

    

    

}

