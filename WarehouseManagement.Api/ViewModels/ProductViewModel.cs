namespace WarehouseManagement.Api.ViewModels;

public class ProductViewModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string SKU { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int QuantityInStock { get; set; }

    public SupplierViewModel? Supplier { get; set; }
}