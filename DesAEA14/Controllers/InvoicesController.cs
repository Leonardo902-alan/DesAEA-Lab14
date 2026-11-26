using DesAEA14.Data;
using DesAEA14.Dtos;
using DesAEA14.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesAEA14.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InvoicesController : ControllerBase
{
    private readonly SalesContext _context;

    public InvoicesController(SalesContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var invoices = await _context.Invoices
            .OrderByDescending(invoice => invoice.Date)
            .Select(invoice => new
            {
                invoice.IdInvoices,
                invoice.CustomersIdCustomers,
                Customer = invoice.Customer!.FirstName + " " + invoice.Customer.LastName,
                invoice.Date,
                invoice.InvoiceNumber,
                invoice.Total,
                Details = invoice.Details.Select(detail => new
                {
                    detail.IdDetails,
                    detail.ProductsIdProducts,
                    Product = detail.Product!.Name,
                    detail.Amount,
                    detail.Price,
                    detail.SubTotal
                })
            })
            .ToListAsync();

        return Ok(invoices);
    }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] InsertInvoiceRequest request)
    {
        var customerExists = await _context.Customers.AnyAsync(customer => customer.IdCustomers == request.IdCustomer);
        if (!customerExists)
        {
            return NotFound(new { message = "No se encontró el cliente.", idCustomer = request.IdCustomer });
        }

        var invoice = new Invoice
        {
            CustomersIdCustomers = request.IdCustomer,
            Date = request.Date == default ? DateTime.Now : request.Date,
            InvoiceNumber = request.InvoiceNumber.Trim(),
            Total = request.Total
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = invoice.IdInvoices }, new
        {
            invoice.IdInvoices,
            invoice.CustomersIdCustomers,
            invoice.Date,
            invoice.InvoiceNumber,
            invoice.Total
        });
    }

    [HttpPost("by-customer")]
    public async Task<IActionResult> InsertList([FromBody] InsertInvoicesByCustomerRequest request)
    {
        if (request.Invoices.Count == 0)
        {
            return BadRequest(new { message = "Envíe al menos una factura." });
        }

        var customerId = request.ResolvedCustomerId;
        var customerExists = await _context.Customers.AnyAsync(customer => customer.IdCustomers == customerId);
        if (!customerExists)
        {
            return NotFound(new { message = "No se encontró el cliente.", idCliente = customerId });
        }

        var invoices = request.Invoices.Select(item => new Invoice
        {
            CustomersIdCustomers = customerId,
            Date = item.Date == default ? DateTime.Now : item.Date,
            InvoiceNumber = item.InvoiceNumber.Trim(),
            Total = item.Total
        }).ToList();

        _context.Invoices.AddRange(invoices);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Facturas registradas.",
            idCliente = customerId,
            invoices = invoices.Select(invoice => new
            {
                invoice.IdInvoices,
                invoice.CustomersIdCustomers,
                invoice.Date,
                invoice.InvoiceNumber,
                invoice.Total
            })
        });
    }

    [HttpPost("details")]
    public async Task<IActionResult> InsertDetails([FromBody] InsertInvoiceDetailsRequest request)
    {
        if (request.Details.Count == 0)
        {
            return BadRequest(new { message = "Envíe al menos un detalle." });
        }

        var invoice = await _context.Invoices.FindAsync(request.IdInvoice);
        if (invoice is null)
        {
            return NotFound(new { message = "No se encontró la factura.", idInvoice = request.IdInvoice });
        }

        if (request.Details.Any(item => item.ResolvedProductId <= 0))
        {
            return BadRequest(new { message = "Cada detalle debe incluir IdProduct." });
        }

        var productIds = request.Details
            .Select(item => item.ResolvedProductId)
            .Distinct()
            .ToList();

        var products = await _context.Products
            .Where(product => productIds.Contains(product.IdProducts))
            .ToListAsync();

        var missing = productIds.Except(products.Select(product => product.IdProducts)).ToList();
        if (missing.Count > 0)
        {
            return NotFound(new { message = "No se encontraron todos los productos.", ids = missing });
        }

        var details = new List<Detail>();
        foreach (var item in request.Details)
        {
            var product = products.First(current => current.IdProducts == item.ResolvedProductId);
            var price = item.Price > 0 ? item.Price : product.Price;
            var subTotal = item.SubTotal > 0 ? item.SubTotal : item.Amount * price;

            details.Add(new Detail
            {
                InvoicesIdInvoices = invoice.IdInvoices,
                ProductsIdProducts = product.IdProducts,
                Amount = item.Amount,
                Price = price,
                SubTotal = subTotal
            });
        }

        _context.Details.AddRange(details);
        await _context.SaveChangesAsync();

        invoice.Total = await _context.Details
            .Where(detail => detail.InvoicesIdInvoices == invoice.IdInvoices)
            .SumAsync(detail => detail.SubTotal);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Detalle de factura registrado.",
            invoice.IdInvoices,
            invoice.InvoiceNumber,
            invoice.Total,
            details = details.Select(detail => new
            {
                detail.IdDetails,
                detail.ProductsIdProducts,
                detail.Amount,
                detail.Price,
                detail.SubTotal
            })
        });
    }
}
