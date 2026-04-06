namespace ECommerce.Controllers;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

[Route("api/[controller]")]
[ApiController]
public class CartsController : ControllerBase
{

    private readonly CartsService _cartService;

    public CartsController(CartsService CartService)
    {
        _cartService = CartService;
    }
    // GET: api/< CartsController>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cart>>> GetAllCarts()
    {
        var Carts = await _cartService.GetAllCartsAsync();
        return Ok(Carts);
    }


    // GET api/<CartsController>/5
    [Authorize(Roles = "Admin")] // Only Admins can access this endpoint
    [HttpGet("{id}")]
    public async Task<ActionResult<Cart>> GetById(int id)
    {
        var Cart = await _cartService.GetById(id);
        return Ok(Cart);
    }

    // POST api/<CartsController>
    [HttpPost]
    public async Task<ActionResult> CreateCart([FromBody] Cart cart)
    {
        var createdCart = await _cartService.CreateCartAsync(cart);
        return Ok(createdCart);
    }

    // PUT api/<CartsController>/5
    [HttpPut]
    public async Task<ActionResult<Cart>> UpdateCartAsync([FromBody] Cart cart)
    {
        var UpdatedCart = await _cartService.UpdateCartAsync(cart);
        return Ok(UpdatedCart);
    }

    // DELETE api/<CartsController>/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var CartExists = await _cartService.DeleteCartAsync(id);
        if (CartExists)
        {
            return Ok();
        }

        return NotFound();
    }

    [HttpPost("AddToCart")]
    [Authorize]
    public async Task<ActionResult> AddToCart([FromBody] CartItem cartItem)
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (userIdClaim == null) return Unauthorized("User ID not found in token.");

        int userId = int.Parse(userIdClaim.Value);

        var stock = await _cartService.CheckStockBool(cartItem.ProductId, cartItem.Quantity);
        if (!stock)
        {
            return BadRequest("Stock is not available");
        }
        var createdCart = await _cartService.AddToCart(userId, cartItem);
        return Ok(createdCart);
    }   

    [HttpDelete("RemoveFromCart/{cartItemId}")]
    public async Task<ActionResult> RemoveFromCart(int cartItemId)
    {
        var cartItemExists = await _cartService.RemoveFromCart(cartItemId);
        if (cartItemExists)
        {
            return Ok();
        }

        return NotFound();
    }

    [HttpGet("CheckStock/{productId}/{quantity}")]
    public async Task<ActionResult> CheckStockNumber(int productId)
    {
        var stock = await _cartService.CheckStockNumber(productId);
        if (stock > 0)
        {
            return Ok("Stock is:" + stock);
        }
        
        return Ok("Product not found"+stock);   
    }

    public async Task<ActionResult> ClearCart(int cartId)
    {
        var clearedCart = await _cartService.ClearCart(cartId);
        if (clearedCart != null)
        {
            return Ok();
        }

        return NotFound();
    }

    public async Task<ActionResult>GetCartWithDetails(int cartId)
    {
        var cart = await _cartService.GetCartWithDetails(cartId);
        return Ok(cart);
    }

}
