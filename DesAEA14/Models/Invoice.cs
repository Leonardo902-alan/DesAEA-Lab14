using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace DesAEA14.Models;

[Table("Invoices")]
public class Invoice
{
    [Key]
    [Column("idInvoices")]
    public int IdInvoices { get; set; }

    [Column("Customers_idCustomers")]
    public int CustomersIdCustomers { get; set; }

    [Column("Date", TypeName = "datetime")]
    public DateTime Date { get; set; }

    [Required]
    [Column("InvoiceNumber", TypeName = "varchar(45)")]
    [StringLength(45)]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Column("Total", TypeName = "float")]
    public double Total { get; set; }

    [ForeignKey(nameof(CustomersIdCustomers))]
    [JsonIgnore]
    public Customer? Customer { get; set; }

    public ICollection<Detail> Details { get; set; } = new List<Detail>();
}
