using Microsoft.EntityFrameworkCore;
using WarehouseManagement.Api.DbFirstModels;

namespace WarehouseManagement.Api.Services;

public class DbFirstProductService
{
    private readonly WarehouseDbFirstContext _context;

    public DbFirstProductService(WarehouseDbFirstContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetProductsBySupplierAsync(
    string supplierName,
    bool descending = false)
    {
    var query = _context.Products
        .Include(p => p.Supplier)
        .Where(p => p.Supplier != null &&
                    p.Supplier.Name.ToLower() == supplierName.ToLower());

    query = descending
        ? query.OrderByDescending(p => p.CreatedAt)
        : query.OrderBy(p => p.CreatedAt);

    return await query.ToListAsync();
    }

    public async Task<object> GroupByExpiryYearAsync()
{
    return await _context.Products
        .Where(p => p.ExpiryDate != null)
        .GroupBy(p => p.ExpiryDate!.Value.Year)
        .Select(g => new
        {
            ExpiryYear = g.Key,
            ProductCount = g.Count()
        })
        .OrderBy(x => x.ExpiryYear)
        .ToListAsync();
        }
        
        public async Task<object> GroupByExpiryYearAndCountryAsync()
        {
            return await _context.Products
        .Where(p => p.ExpiryDate != null && p.Supplier != null)
        .GroupBy(p => new
        {
            Year = p.ExpiryDate!.Value.Year,
            Country = p.Supplier!.Country
        })
        .Select(g => new
        {
            ExpiryYear = g.Key.Year,
            SupplierCountry = g.Key.Country,
            ProductCount = g.Count()
        })
        .OrderBy(x => x.ExpiryYear)
        .ThenBy(x => x.SupplierCountry)
        .ToListAsync();
        }
        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Products.CountAsync();
            }
            public async Task<List<Product>> GetPagedProductsAsync(
                int pageNumber,
                int pageSize)
                
                {
                    return await _context.Products
                    .OrderBy(p => p.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
        }
}