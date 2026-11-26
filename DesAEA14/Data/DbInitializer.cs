using DesAEA14.Models;
using Microsoft.EntityFrameworkCore;

namespace DesAEA14.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(SalesContext context)
    {
        await context.Database.MigrateAsync();

        if (await context.Customers.AnyAsync())
        {
            return;
        }

        var juan = new Customer
        {
            FirstName = "Juan",
            LastName = "Perez",
            DocumentNumber = "45678912"
        };
        var maria = new Customer
        {
            FirstName = "Maria",
            LastName = "Lopez",
            DocumentNumber = "78912345"
        };
        context.Customers.AddRange(juan, maria);

        var laptop = new Product { Name = "Laptop", Price = 2500 };
        var mouse = new Product { Name = "Mouse", Price = 45.5 };
        var teclado = new Product { Name = "Teclado", Price = 80 };
        context.Products.AddRange(laptop, mouse, teclado);

        await context.SaveChangesAsync();

        var invoice = new Invoice
        {
            CustomersIdCustomers = juan.IdCustomers,
            Date = new DateTime(2026, 11, 20, 10, 30, 0),
            InvoiceNumber = "F001-0001",
            Total = 2591
        };
        context.Invoices.Add(invoice);
        await context.SaveChangesAsync();

        context.Details.AddRange(
            new Detail
            {
                InvoicesIdInvoices = invoice.IdInvoices,
                ProductsIdProducts = laptop.IdProducts,
                Amount = 1,
                Price = 2500,
                SubTotal = 2500
            },
            new Detail
            {
                InvoicesIdInvoices = invoice.IdInvoices,
                ProductsIdProducts = mouse.IdProducts,
                Amount = 2,
                Price = 45.5,
                SubTotal = 91
            });

        await context.SaveChangesAsync();
    }
}
