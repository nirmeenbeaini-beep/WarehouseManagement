using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseManagement.Api.Models;

public class Supplier
{
    public Guid SupplierId { get; set; }

    [NotMapped]
    public Guid Id
    { 
        get => SupplierId;
        set => SupplierId = value;
    }
    public string Name { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string ContactEmail { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}