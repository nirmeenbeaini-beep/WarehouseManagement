using WarehouseManagement.Api.Data;
using WarehouseManagement.Api.Models;
using WarehouseManagement.Api.Contracts;


namespace WarehouseManagement.Api.Services;

public class ProductService
{
     public List<Product> GetAll(bool onlyAvailable)
    {
        return FakeWarehouseStore.Products
            .Where(p => !onlyAvailable || p.QuantityInStock > 0)
            .OrderByDescending(p => p.CreatedAt)
            .ToList();
    }

    public Product? GetById(Guid id)
    {
        return FakeWarehouseStore.Products
             .FirstOrDefault(p => p.Id == id);
    }

    public List<Product> Search(string? name, string? supplier)
    {
        var products = FakeWarehouseStore.Products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            products = products.Where(p =>
                p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(supplier))
        {
            products = products.Where(p =>
                p.SupplierName.Contains(supplier, StringComparison.OrdinalIgnoreCase));
        }

        return products.ToList();
    }

    public bool SkuExists(string sku)
    {
        return FakeWarehouseStore.Products.Any(p =>
            p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase));
    }

    public Product Create(CreateProductRequest request)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            SKU = request.SKU,
            Description = request.Description,
            Price = request.Price,
            QuantityInStock = request.QuantityInStock,
            SupplierName = request.SupplierName,
            ExpiryDate = request.ExpiryDate,
            IsArchived = false,
            CreatedAt = DateTime.UtcNow,
            LastUpdatedAt = null
        };

        FakeWarehouseStore.Products.Add(product);

        return product;
    }

    public Product? UpdateQuantity(Guid id, int quantity)
    {
        var product = GetById(id);

        if (product is null)
        {
            return null;
        }

        product.QuantityInStock = quantity;
        product.LastUpdatedAt = DateTime.UtcNow;

        return product;
    }

    public Product? UpdatePrice(Guid id, decimal price)
    {
        var product = GetById(id);

        if (product is null)
        {
            return null;
        }

        var oldPrice = product.Price;

        product.Price = price;
        product.LastUpdatedAt = DateTime.UtcNow;

        Console.WriteLine(
            $"Product {product.Id} price changed from {oldPrice} to {product.Price}"
        );

        return product;
    }

    public Product? Archive(Guid id)
    {
        var product = GetById(id);

        if (product is null)
        {
            return null;
        }

        product.IsArchived = true;
        product.LastUpdatedAt = DateTime.UtcNow;

        return product;
    }

    public Product? AssignSupplier(Guid productId, Supplier supplier)
    {
        var product = GetById(productId);

        if (product is null)
        {
            return null;
        }

        product.SupplierName = supplier.Name;
        product.LastUpdatedAt = DateTime.UtcNow;

        return product;
    }
}