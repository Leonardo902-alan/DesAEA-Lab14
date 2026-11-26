using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace DesAEA14.Models;

[Table("Customers")]
public class Customer
{
    [Key]
    [Column("idCustomers")]
    public int IdCustomers { get; set; }

    [Required]
    [Column("FirstName", TypeName = "varchar(45)")]
    [StringLength(45)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [Column("LastName", TypeName = "varchar(45)")]
    [StringLength(45)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [Column("DocumentNumber", TypeName = "varchar(45)")]
    [StringLength(45)]
    public string DocumentNumber { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
