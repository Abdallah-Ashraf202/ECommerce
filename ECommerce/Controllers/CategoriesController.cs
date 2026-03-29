namespace ECommerce.Controllers;
using global::ECommerce.Models;
using global::ECommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{

    private readonly CategoryService _categoryService;

    public CategoriesController(CategoryService CategoryService)
    {
        _categoryService = CategoryService;
    }
    // GET: api/< CartsController>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetAllCategories()
    {
        var Categories = await _categoryService.GetAllCategoriesAsync();
        return Ok(Categories);
    }


    // GET api/<CategoriesController>/5
    [Authorize(Roles = "Admin")] // Only Admins can access this endpoint
    [HttpGet("{id}")]
    public async Task<ActionResult<Category>> GetById(int id)
    {
        var Category = await _categoryService.GetById(id);
        return Ok(Category);
    }

    // POST api/<CategoriesController>
    [HttpPost]
    public async Task<ActionResult> CreateCategory([FromBody] Category category)
    {
        var createdCategory = await _categoryService.CreateCategoryAsync(category);
        return Ok(createdCategory);
    }

    // PUT api/<CategoriesController>/5
    [HttpPut]
    public async Task<ActionResult<Category>> UpdateCategoryAsync([FromBody] Category category)
    {
        var UpdatedCategory = await _categoryService.UpdateCategoryAsync(category);
        return Ok(UpdatedCategory);
    }

    // DELETE api/<CategoriesController>/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var CategoryExists = await _categoryService.DeleteCategoryAsync(id);
        if (CategoryExists)
        {
            return Ok();
        }

        return NotFound();
    }




}
