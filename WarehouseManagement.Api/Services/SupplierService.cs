using WarehouseManagement.Api.Contracts;
using WarehouseManagement.Api.Models;

namespace WarehouseManagement.Api.Services;

public class SupplierService
{
    private static readonly List<Supplier> Suppliers = new();

    public List<Supplier> GetAll()
    {
        return Suppliers;
    }

    public Supplier? GetById(Guid id)
    {
        return Suppliers.FirstOrDefault(s => s.Id == id);
    }

    public Supplier Create(CreateSupplierRequest request)
    {
        var supplier = new Supplier
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Country = request.Country,
            ContactEmail = request.ContactEmail,
            PhoneNumber = request.PhoneNumber,
            IsActive = true
        };

        Suppliers.Add(supplier);

        return supplier;
    }

    public bool Deactivate(Guid id)
    {
        var supplier = Suppliers.FirstOrDefault(s => s.Id == id);

        if (supplier is null)
        {
            return false;
        }

        supplier.IsActive = false;

        return true;
    }
}