using Microsoft.EntityFrameworkCore;
using WarehouseManagement.Api.Contracts;
using WarehouseManagement.Api.Data;
using WarehouseManagement.Api.Models;

namespace WarehouseManagement.Api.Services;

public class ProductService
{
    private readonly WarehouseDbContext _context;

    public ProductService(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync(bool onlyAvailable)
    {
        var query = _context.Products
            .Include(p => p.Supplier)
            .Include(p => p.ProductImages)
            .AsQueryable();

        if (onlyAvailable)
        {
            query = query.Where(p => p.QuantityInStock > 0);
        }

        return await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _context.Products
            .Include(p => p.Supplier)
            .Include(p => p.ProductImages)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Product>> SearchAsync(
        string? name,
        string? supplier)
    {
        var query = _context.Products
            .Include(p => p.Supplier)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, $"%{name}%"));
        }

        if (!string.IsNullOrWhiteSpace(supplier))
        {
            query = query.Where(p =>
                p.Supplier != null &&
                EF.Functions.ILike(
                    p.Supplier.Name,
                    $"%{supplier}%"));
        }

        return await query.ToListAsync();
    }

    public async Task<bool> SkuExistsAsync(string sku)
    {
        return await _context.Products
            .AnyAsync(p => p.SKU.ToLower() == sku.ToLower());
    }

    public async Task<Product> CreateAsync(
        CreateProductRequest request)
    {
        Supplier? supplier = null;

        if (!string.IsNullOrWhiteSpace(request.SupplierName))
        {
            supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s =>
                    s.Name.ToLower() ==
                    request.SupplierName.ToLower());
        }

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            SKU = request.SKU,
            Description = request.Description,
            Price = request.Price,
            QuantityInStock = request.QuantityInStock,
            SupplierId = supplier?.SupplierId,
            Supplier = supplier,
            ExpiryDate = request.ExpiryDate,
            IsArchived = false,
            CreatedAt = DateTime.UtcNow,
            LastUpdatedAt = null
        };

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<Product?> UpdateQuantityAsync(
        Guid id,
        int quantity)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
        {
            return null;
        }

        product.QuantityInStock = quantity;
        product.LastUpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<Product?> UpdatePriceAsync(
        Guid id,
        decimal price)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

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

        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<Product?> ArchiveAsync(Guid id)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
        {
            return null;
        }

        product.IsArchived = true;
        product.LastUpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<Product?> AssignSupplierAsync(
        Guid productId,
        Supplier supplier)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product is null)
        {
            return null;
        }

        product.SupplierId = supplier.SupplierId;
        product.Supplier = supplier;
        product.LastUpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return product;
    }
    public async Task<ProductImage?> AddImageAsync(
    Guid productId,
    string fileName,
    string filePath)
{
    var product = await _context.Products
        .FirstOrDefaultAsync(p => p.Id == productId);

    if (product is null)
    {
        return null;
    }

    var productImage = new ProductImage
    {
        Id = Guid.NewGuid(),
        ProductId = productId,
        FileName = fileName,
        FilePath = filePath
    };

    await _context.ProductImages.AddAsync(productImage);
    await _context.SaveChangesAsync();

    return productImage;
}
}