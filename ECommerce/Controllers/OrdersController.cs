namespace ECommerce.Controllers;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{

    private readonly OrdersService _orderService;

    public OrdersController(OrdersService OrderService)
    {
        _orderService = OrderService;
    }
    // GET: api/< CartsController>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetAllOrders()
    {
        var Orders = await _orderService.GetAllOrdersAsync();
        return Ok(Orders);
    }


    // GET api/<CartsController>/5
    [Authorize(Roles = "Admin")] // Only Admins can access this endpoint
    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetById(int id)
    {
        var Order = await _orderService.GetById(id);
        return Ok(Order);
    }

    // POST api/<OrdersController>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult> CreateOrder()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (userIdClaim == null) return Unauthorized("User ID not found in token.");

        int userId = int.Parse(userIdClaim.Value);
        
        try
        {
            var createdOrder = await _orderService.CreateOrder(userId);
            return Ok(createdOrder);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // PUT api/<OrdersController>/5
    [HttpPut]
    public async Task<ActionResult<Order>> UpdateOrderAsync([FromBody] Order order)
    {
        var UpdatedOrder = await _orderService.UpdateOrderAsync(order);
        return Ok(UpdatedOrder);
    }

    // DELETE api/<OrdersController>/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var OrderExists = await _orderService.DeleteOrderAsync(id);
        if (OrderExists)
        {
            return Ok();
        }

        return NotFound();
    }
}
