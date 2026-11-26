using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace DesAEA14.Models;

[Table("Products")]
public class Product
{
    [Key]
    [Column("idProducts")]
    public int IdProducts { get; set; }

    [Required]
    [Column("Name", TypeName = "varchar(45)")]
    [StringLength(45)]
    public string Name { get; set; } = string.Empty;

    [Column("Price", TypeName = "float")]
    public double Price { get; set; }

    [JsonIgnore]
    public ICollection<Detail> Details { get; set; } = new List<Detail>();
}
