using DesAEA14.Data;
using DesAEA14.Dtos;
using DesAEA14.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesAEA14.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly SalesContext _context;

    public CustomersController(SalesContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await _context.Customers
            .OrderBy(customer => customer.LastName)
            .ThenBy(customer => customer.FirstName)
            .Select(customer => new
            {
                customer.IdCustomers,
                customer.FirstName,
                customer.LastName,
                customer.DocumentNumber
            })
            .ToListAsync();

        return Ok(customers);
    }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] InsertCustomerRequest request)
    {
        var customer = new Customer
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            DocumentNumber = request.DocumentNumber.Trim()
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = customer.IdCustomers }, customer);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound(new { message = "No se encontró el cliente.", id });
        }

        var hasInvoices = await _context.Invoices.AnyAsync(invoice => invoice.CustomersIdCustomers == id);
        if (hasInvoices)
        {
            return Conflict(new { message = "No se puede eliminar el cliente porque tiene facturas.", id });
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Cliente eliminado.", id });
    }

    [HttpPut("document-number")]
    public async Task<IActionResult> UpdateDocumentNumber([FromBody] UpdateDocumentNumberRequest request)
    {
        var customer = await _context.Customers.FindAsync(request.Id);
        if (customer is null)
        {
            return NotFound(new { message = "No se encontró el cliente.", id = request.Id });
        }

        customer.DocumentNumber = request.DocumentNumber.Trim();
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Número de documento actualizado.",
            customer.IdCustomers,
            customer.FirstName,
            customer.LastName,
            customer.DocumentNumber
        });
    }
}
