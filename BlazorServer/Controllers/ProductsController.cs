using BlazorServer.Data;
using BlazorShared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlazorServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(ProductsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetProducts()
    {
        var products = await db.Products
            .AsNoTracking()
            .OrderBy(product => product.Id)
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);

        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        var normalizedName = product.Name.Trim();
        var productNames = await db.Products
            .AsNoTracking()
            .Select(item => item.Name)
            .ToListAsync();

        if (productNames.Any(name => string.Equals(name.Trim(), normalizedName, StringComparison.CurrentCultureIgnoreCase)))
        {
            return Conflict("Товар с таким названием уже существует.");
        }

        product.Id = 0;
        product.Name = normalizedName;
        product.Description = product.Description.Trim();
        product.CreatedAt = DateTime.UtcNow;

        db.Products.Add(product);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProduct(Product product)
    {
        if (product.Id <= 0)
        {
            return BadRequest("Не указан идентификатор товара.");
        }

        return await UpdateProductById(product.Id, product);
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> UpdateProduct(int id, Product product)
    {
        return UpdateProductById(id, product);
    }

    [HttpDelete]
    public Task<IActionResult> DeleteProduct([FromQuery] int id)
    {
        return DeleteProductById(id);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> DeleteProductByRoute(int id)
    {
        return DeleteProductById(id);
    }

    private async Task<IActionResult> UpdateProductById(int id, Product product)
    {
        var existingProduct = await db.Products.FirstOrDefaultAsync(item => item.Id == id);

        if (existingProduct is null)
        {
            return NotFound();
        }

        existingProduct.Name = product.Name.Trim();
        existingProduct.Price = product.Price;
        existingProduct.Quantity = product.Quantity;
        existingProduct.Description = product.Description.Trim();

        await db.SaveChangesAsync();

        return NoContent();
    }

    private async Task<IActionResult> DeleteProductById(int id)
    {
        var product = await db.Products.FirstOrDefaultAsync(item => item.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        db.Products.Remove(product);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
