namespace ECommerce.Controllers;
using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{

    private readonly ProductsService _productService;

    public ProductsController(ProductsService ProductService)
    {
        _productService = ProductService;
    }
    // GET: api/<ProductsController>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAllProducts()
    {
        var Products = await _productService.GetAllProductsAsync();
        return Ok(Products);
    }


    // GET api/<UsersController>/5
    [Authorize(Roles = "Admin")] // Only Admins can access this endpoint
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var Product = await _productService.GetById(id);
        return Ok(Product);
    }

    // POST api/<UsersController>
    [HttpPost]
    public async Task<ActionResult> CreateProduct([FromBody] Product product)
    {
        var createdProduct = await _productService.CreateProductAsync(product);
        return Ok(createdProduct);
    }

    // PUT api/<UsersController>/5
    [HttpPut]
    public async Task<ActionResult<Product>> UpdateProductAsync([FromBody] Product product)
    {
        var UpdatedProduct = await _productService.UpdateProductAsync(product);
        return Ok(UpdatedProduct);
    }

    // DELETE api/<UsersController>/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var ProductExists = await _productService.DeleteProductAsync(id);
        if (ProductExists)
        {
            return Ok();
        }

        return NotFound();
    }




}

