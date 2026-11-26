using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace DesAEA14.Models;

[Table("Details")]
public class Detail
{
    [Key]
    [Column("idDetails")]
    public int IdDetails { get; set; }

    [Column("Products_idProducts")]
    public int ProductsIdProducts { get; set; }

    [Column("Invoices_idInvoices")]
    public int InvoicesIdInvoices { get; set; }

    [Column("Amount")]
    public int Amount { get; set; }

    [Column("Price", TypeName = "float")]
    public double Price { get; set; }

    [Column("SubTotal", TypeName = "float")]
    public double SubTotal { get; set; }

    [ForeignKey(nameof(ProductsIdProducts))]
    [JsonIgnore]
    public Product? Product { get; set; }

    [ForeignKey(nameof(InvoicesIdInvoices))]
    [JsonIgnore]
    public Invoice? Invoice { get; set; }
}
