using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DesAEA14.Dtos;

public class InsertProductRequest
{
    [Required]
    [StringLength(45)]
    public string Name { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public double Price { get; set; }
}

public class UpdateProductPriceRequest
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }

    [Range(0, double.MaxValue)]
    public double Precio { get; set; }
}

public class ProductDeleteItem
{
    public int Id { get; set; }

    public int IdProducts { get; set; }

    [JsonIgnore]
    public int ResolvedId => Id > 0 ? Id : IdProducts;
}

public class InsertCustomerRequest
{
    [Required]
    [StringLength(45)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(45)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(45)]
    public string DocumentNumber { get; set; } = string.Empty;
}

public class UpdateDocumentNumberRequest
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }

    [Required]
    [StringLength(45)]
    public string DocumentNumber { get; set; } = string.Empty;
}

public class InsertInvoiceRequest
{
    [Range(1, int.MaxValue)]
    public int IdCustomer { get; set; }

    public DateTime Date { get; set; }

    [Required]
    [StringLength(45)]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public double Total { get; set; }
}

public class InsertInvoicesByCustomerRequest
{
    public int IdCliente { get; set; }

    public int IdCustomer { get; set; }

    [MinLength(1)]
    public List<InvoiceItemRequest> Invoices { get; set; } = new();

    [JsonIgnore]
    public int ResolvedCustomerId => IdCliente > 0 ? IdCliente : IdCustomer;
}

public class InvoiceItemRequest
{
    public DateTime Date { get; set; }

    [Required]
    [StringLength(45)]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public double Total { get; set; }
}

public class InsertInvoiceDetailsRequest
{
    [Range(1, int.MaxValue)]
    public int IdInvoice { get; set; }

    [MinLength(1)]
    public List<DetailItemRequest> Details { get; set; } = new();
}

public class DetailItemRequest
{
    public int IdProduct { get; set; }

    public int ProductsIdProducts { get; set; }

    [Range(1, int.MaxValue)]
    public int Amount { get; set; }

    [Range(0, double.MaxValue)]
    public double Price { get; set; }

    [Range(0, double.MaxValue)]
    public double SubTotal { get; set; }

    [JsonIgnore]
    public int ResolvedProductId => IdProduct > 0 ? IdProduct : ProductsIdProducts;
}
