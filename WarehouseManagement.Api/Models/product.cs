using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseManagement.Api.Models;

public class Product
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string SKU { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int QuantityInStock { get; set; }

    public Guid? SupplierId { get; set; }
    
    public Supplier? Supplier { get; set; }

    [NotMapped]
    public string SupplierName
    {
        get => Supplier?.Name ?? string.Empty;
        set
        {
        if (Supplier is null)
        {
            Supplier = new Supplier();
        }

        Supplier.Name = value;
        }
    }

    public DateTime? ExpiryDate { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? LastUpdatedAt { get; set; }

    public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
}