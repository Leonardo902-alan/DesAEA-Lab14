using DesAEA14.Models;
using Microsoft.EntityFrameworkCore;

namespace DesAEA14.Data;

public class SalesContext : DbContext
{
    public SalesContext(DbContextOptions<SalesContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Detail> Details => Set<Detail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasOne(invoice => invoice.Customer)
                .WithMany(customer => customer.Invoices)
                .HasForeignKey(invoice => invoice.CustomersIdCustomers)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(invoice => invoice.Date)
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Detail>(entity =>
        {
            entity.HasOne(detail => detail.Invoice)
                .WithMany(invoice => invoice.Details)
                .HasForeignKey(detail => detail.InvoicesIdInvoices)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(detail => detail.Product)
                .WithMany(product => product.Details)
                .HasForeignKey(detail => detail.ProductsIdProducts)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
