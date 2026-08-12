using Microsoft.EntityFrameworkCore;
using WarehouseManagement.Api.Contracts;
using WarehouseManagement.Api.Data;
using WarehouseManagement.Api.Models;

namespace WarehouseManagement.Api.Services;

public class SupplierService
{
    private readonly WarehouseDbContext _context;

    public SupplierService(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<List<Supplier>> GetAllAsync()
    {
        return await _context.Suppliers
            .ToListAsync();
    }

    public async Task<Supplier?> GetByIdAsync(Guid id)
    {
        return await _context.Suppliers
            .FirstOrDefaultAsync(s => s.SupplierId == id);
    }

    public async Task<Supplier> CreateAsync(CreateSupplierRequest request)
    {
        var supplier = new Supplier
        {
            SupplierId = Guid.NewGuid(),
            Name = request.Name,
            Country = request.Country,
            ContactEmail = request.ContactEmail,
            PhoneNumber = request.PhoneNumber,
            IsActive = true
        };

        await _context.Suppliers.AddAsync(supplier);
        await _context.SaveChangesAsync();

        return supplier;
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.SupplierId == id);

        if (supplier is null)
        {
            return false;
        }

        supplier.IsActive = false;

        await _context.SaveChangesAsync();

        return true;
    }
}