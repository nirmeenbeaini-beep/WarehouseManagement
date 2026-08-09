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
    private readonly ProductService _productService;
    private readonly SupplierService _supplierService;
    
    public ProductsController(
    ProductService productService,
    SupplierService supplierService)
    {
    _productService = productService;
    _supplierService = supplierService;
    }
    [HttpGet]
    public IActionResult GetAll([FromQuery] bool onlyAvailable = false)
    {
        return Ok(_productService.GetAll(onlyAvailable));
    }

    [HttpGet("{id}")]
    public IActionResult GetById([FromRoute] Guid id)
    {
    var product = _productService.GetById(id);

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
    
    return Ok(_productService.Search(name, supplier));
    }


    [HttpPost]
    public IActionResult Create([FromBody] CreateProductRequest request)
    {
    if (_productService.SkuExists(request.SKU))
    {
        return BadRequest("A product with this SKU already exists.");
    }

    var product = _productService.Create(request);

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

    var product = _productService.UpdateQuantity(
        id,
        request.QuantityInStock
    );

    if (product is null)
    {
        return NotFound();
    }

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

    var product = _productService.UpdatePrice(id, request.Price);

    if (product is null)
    {
        return NotFound();
    }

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
    var product = _productService.Archive(id);

    if (product is null)
    {
        return NotFound();
    }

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
    var product = _productService.GetById(id);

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
        return BadRequest(
            "Archived products cannot be assigned to a supplier."
        );
    }

    var updatedProduct = _productService.AssignSupplier(id, supplier);

    return Ok(updatedProduct);
    }
}
