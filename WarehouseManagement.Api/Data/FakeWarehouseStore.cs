using WarehouseManagement.Api.Models;

namespace WarehouseManagement.Api.Data;

public static class FakeWarehouseStore
{
    public static List<Product> Products { get; } = new()
{
    new Product
    {
        Id = Guid.NewGuid(),
        Name = "Laptop",
        SKU = "LAP-001",
        Description = "Business laptop",
        Price = 1200.00m,
        QuantityInStock = 10,
        SupplierName = "Tech Supplier",
        ExpiryDate = null,
        IsArchived = false,
        CreatedAt = DateTime.UtcNow,
        LastUpdatedAt = null
    },

    new Product
    {
        Id = Guid.NewGuid(),
        Name = "Mouse",
        SKU = "MOU-001",
        Description = "Wireless mouse",
        Price = 25.00m,
        QuantityInStock = 50,
        SupplierName = "Tech Supplier",
        ExpiryDate = null,
        IsArchived = false,
        CreatedAt = DateTime.UtcNow,
        LastUpdatedAt = null
    },

    new Product
    {
        Id = Guid.NewGuid(),
        Name = "Keyboard",
        SKU = "KEY-001",
        Description = "Mechanical keyboard",
        Price = 70.00m,
        QuantityInStock = 30,
        SupplierName = "Tech Supplier",
        ExpiryDate = null,
        IsArchived = false,
        CreatedAt = DateTime.UtcNow,
        LastUpdatedAt = null
    },

    new Product
    {
        Id = Guid.NewGuid(),
        Name = "Scanner",
        SKU = "SCA-001",
        Description = "Document scanner",
        Price = 250.00m,
        QuantityInStock = 8,
        SupplierName = "Office Supplier",
        ExpiryDate = null,
        IsArchived = false,
        CreatedAt = DateTime.UtcNow,
        LastUpdatedAt = null
    },

    new Product
    {
        Id = Guid.NewGuid(),
        Name = "Printer",
        SKU = "PRI-001",
        Description = "Laser printer",
        Price = 300.00m,
        QuantityInStock = 12,
        SupplierName = "Office Supplier",
        ExpiryDate = null,
        IsArchived = false,
        CreatedAt = DateTime.UtcNow,
        LastUpdatedAt = null
    },

    new Product
    {
        Id = Guid.NewGuid(),
        Name = "Monitor",
        SKU = "MON-001",
        Description = "24-inch monitor",
        Price = 180.00m,
        QuantityInStock = 20,
        SupplierName = "Display Supplier",
        ExpiryDate = null,
        IsArchived = false,
        CreatedAt = DateTime.UtcNow,
        LastUpdatedAt = null
    },

    new Product
    {
        Id = Guid.NewGuid(),
        Name = "Webcam",
        SKU = "WEB-001",
        Description = "HD webcam",
        Price = 60.00m,
        QuantityInStock = 15,
        SupplierName = "Tech Supplier",
        ExpiryDate = null,
        IsArchived = false,
        CreatedAt = DateTime.UtcNow,
        LastUpdatedAt = null
    },

    new Product
    {
        Id = Guid.NewGuid(),
        Name = "Headset",
        SKU = "HEA-001",
        Description = "USB headset",
        Price = 45.00m,
        QuantityInStock = 25,
        SupplierName = "Audio Supplier",
        ExpiryDate = null,
        IsArchived = false,
        CreatedAt = DateTime.UtcNow,
        LastUpdatedAt = null
    },

    new Product
    {
        Id = Guid.NewGuid(),
        Name = "USB Hub",
        SKU = "USB-001",
        Description = "Four-port USB hub",
        Price = 30.00m,
        QuantityInStock = 40,
        SupplierName = "Tech Supplier",
        ExpiryDate = null,
        IsArchived = false,
        CreatedAt = DateTime.UtcNow,
        LastUpdatedAt = null
    },

    new Product
    {
        Id = Guid.NewGuid(),
        Name = "Projector",
        SKU = "PRO-001",
        Description = "Office projector",
        Price = 650.00m,
        QuantityInStock = 5,
        SupplierName = "Display Supplier",
        ExpiryDate = null,
        IsArchived = false,
        CreatedAt = DateTime.UtcNow,
        LastUpdatedAt = null
    }
};
}