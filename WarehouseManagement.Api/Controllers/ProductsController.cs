using Microsoft.AspNetCore.Mvc;
using WarehouseManagement.Api.Data;
using WarehouseManagement.Api.Contracts;
using WarehouseManagement.Api.Models;
using System.Globalization;
using WarehouseManagement.Api.Services;

namespace WarehouseManagement.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly SupplierService _supplierService;

    public ProductsController(SupplierService supplierService)
    {
        _supplierService = supplierService;
    }
     [HttpGet]
    public IActionResult GetAll([FromQuery] bool onlyAvailable = false)
    {
        var products = FakeWarehouseStore.Products
            .Where(p => !onlyAvailable || p.QuantityInStock > 0)
            .OrderByDescending(p => p.CreatedAt)
            .ToList();

        return Ok(products);
    }

    [HttpGet("{id}")]
    public IActionResult GetById([FromRoute] Guid id)
    {
        var product = FakeWarehouseStore.Products
        .FirstOrDefault(p => p.Id == id);
        
        if (product is null)
        {
            return NotFound();
        }
        
    return Ok(product);
    }

    [HttpGet("search")]
    public IActionResult Search(
    [FromQuery] string? name,
    [FromQuery] string? supplier)
    {
    if (string.IsNullOrWhiteSpace(name) &&
        string.IsNullOrWhiteSpace(supplier))
    {
        return BadRequest("At least one search parameter is required.");
    }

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

    return Ok(products.ToList());
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateProductRequest request)
    {
    var duplicateSku = FakeWarehouseStore.Products
        .Any(p => p.SKU.Equals(request.SKU, StringComparison.OrdinalIgnoreCase));

    if (duplicateSku)
    {
        return BadRequest("A product with this SKU already exists.");
    }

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

    return CreatedAtAction(
        nameof(GetById),
        new { id = product.Id },
        product
    );
    }

    [HttpPost("{id}/quantity")]
    public IActionResult UpdateQuantity(
    [FromRoute] Guid id,
    [FromBody] UpdateProductQuantityRequest request)
{
    if (request.QuantityInStock < 0)
    {
        return BadRequest("Quantity cannot be negative.");
    }

    var product = FakeWarehouseStore.Products
        .FirstOrDefault(p => p.Id == id);

    if (product is null)
    {
        return NotFound();
    }

    product.QuantityInStock = request.QuantityInStock;
    product.LastUpdatedAt = DateTime.UtcNow;

    return Ok(product);
    }

    [HttpPost("{id}/price")]
    public IActionResult UpdatePrice(
    [FromRoute] Guid id,
    [FromBody] UpdateProductPriceRequest request)
    {
    if (request.Price <= 0)
    {
        return BadRequest("Price must be greater than 0.");
    }

    var product = FakeWarehouseStore.Products
        .FirstOrDefault(p => p.Id == id);

    if (product is null)
    {
        return NotFound();
    }

    var oldPrice = product.Price;

    product.Price = request.Price;
    product.LastUpdatedAt = DateTime.UtcNow;

    Console.WriteLine(
        $"Product {product.Id} price changed from {oldPrice} to {product.Price}"
    );

    return Ok(product);
    }

    [HttpPost("{id}/image")]
    public async Task<IActionResult> UploadImage(
    [FromRoute] Guid id,
    [FromForm] IFormFile file)
    {
    var product = FakeWarehouseStore.Products
        .FirstOrDefault(p => p.Id == id);

    if (product is null)
    {
        return NotFound();
    }

    if (file is null || file.Length == 0)
    {
        return BadRequest("No file uploaded.");
    }

    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

    if (!allowedExtensions.Contains(extension))
    {
        return BadRequest("Only JPG and PNG files are allowed.");
    }

    if (file.Length > 2 * 1024 * 1024)
    {
        return BadRequest("File size must not exceed 2 MB.");
    }

    var uploadsFolder = Path.Combine(
        Directory.GetCurrentDirectory(),
        "wwwroot",
        "uploads"
    );

    Directory.CreateDirectory(uploadsFolder);

    var fileName = $"{Guid.NewGuid()}{extension}";
    var filePath = Path.Combine(uploadsFolder, fileName);

    using (var stream = new FileStream(filePath, FileMode.Create))
    {
        await file.CopyToAsync(stream);
    }

    var productImage = new ProductImage
    {
        ProductId = product.Id,
        FileName = fileName,
        FilePath = $"/uploads/{fileName}"
    };

    return Ok(productImage);
    }


    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] Guid id)
    {
    var product = FakeWarehouseStore.Products
        .FirstOrDefault(p => p.Id == id);

    if (product is null)
    {
        return NotFound();
    }

    product.IsArchived = true;
    product.LastUpdatedAt = DateTime.UtcNow;

    return Ok(product);
    }

    [HttpGet("server-time")]
    public IActionResult GetServerTime(
    [FromHeader(Name = "Accept-Language")] string? language)
    {
    var supportedLanguages = new[] { "en-US", "fr-FR", "ar-LB" };

    if (string.IsNullOrWhiteSpace(language) ||
        !supportedLanguages.Contains(language))
    {
        language = "en-US";
    }

    var culture = new CultureInfo(language);

    var formattedDate = DateTime.Now.ToString("F", culture);

    return Ok(new
    {
        language,
        serverTime = formattedDate
    });
    }
    
    [HttpPost("{id}/assign-supplier/{supplierId}")]
    public IActionResult AssignSupplier(
    [FromRoute] Guid id,
    [FromRoute] Guid supplierId)
    {
    var product = FakeWarehouseStore.Products
        .FirstOrDefault(p => p.Id == id);

    if (product is null)
    {
        return NotFound("Product not found.");
    }

    var supplier = _supplierService.GetById(supplierId);

    if (supplier is null)
    {
        return NotFound("Supplier not found.");
    }

    if (product.IsArchived)
    {
        return BadRequest("Archived products cannot be assigned to a supplier.");
    }

    product.SupplierName = supplier.Name;
    product.LastUpdatedAt = DateTime.UtcNow;

    return Ok(product);
    }
}
