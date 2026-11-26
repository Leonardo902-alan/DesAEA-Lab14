using DesAEA14.Data;
using DesAEA14.Dtos;
using DesAEA14.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesAEA14.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly SalesContext _context;

    public ProductsController(SalesContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _context.Products
            .OrderBy(product => product.Name)
            .Select(product => new
            {
                product.IdProducts,
                product.Name,
                product.Price
            })
            .ToListAsync();

        return Ok(products);
    }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] InsertProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name.Trim(),
            Price = request.Price
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = product.IdProducts }, product);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound(new { message = "No se encontró el producto.", id });
        }

        var hasDetails = await _context.Details.AnyAsync(detail => detail.ProductsIdProducts == id);
        if (hasDetails)
        {
            return Conflict(new { message = "No se puede eliminar el producto porque tiene detalles de factura.", id });
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Producto eliminado.", id });
    }

    [HttpPut("price")]
    public async Task<IActionResult> UpdatePrice([FromBody] UpdateProductPriceRequest request)
    {
        var product = await _context.Products.FindAsync(request.Id);
        if (product is null)
        {
            return NotFound(new { message = "No se encontró el producto.", id = request.Id });
        }

        product.Price = request.Precio;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Precio actualizado.",
            product.IdProducts,
            product.Name,
            product.Price
        });
    }

    [HttpDelete("list")]
    public async Task<IActionResult> DeleteList([FromBody] List<ProductDeleteItem> products)
    {
        if (products is null || products.Count == 0)
        {
            return BadRequest(new { message = "Envíe la lista de productos a eliminar." });
        }

        var ids = products
            .Select(item => item.ResolvedId)
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (ids.Count == 0)
        {
            return BadRequest(new { message = "Cada producto debe incluir Id o idProducts." });
        }

        var existing = await _context.Products
            .Where(product => ids.Contains(product.IdProducts))
            .ToListAsync();

        var missing = ids.Except(existing.Select(product => product.IdProducts)).ToList();
        if (missing.Count > 0)
        {
            return NotFound(new { message = "No se encontraron todos los productos.", ids = missing });
        }

        var blocked = await _context.Details
            .Where(detail => ids.Contains(detail.ProductsIdProducts))
            .Select(detail => detail.ProductsIdProducts)
            .Distinct()
            .ToListAsync();

        if (blocked.Count > 0)
        {
            return Conflict(new
            {
                message = "No se eliminó ningún producto porque algunos tienen detalles de factura.",
                ids = blocked
            });
        }

        _context.Products.RemoveRange(existing);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Productos eliminados.", deleted = ids.Count, ids });
    }
}
