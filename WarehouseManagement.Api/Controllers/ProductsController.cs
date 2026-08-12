using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using AutoMapper;
using WarehouseManagement.Api.Contracts;
using WarehouseManagement.Api.Services;
using WarehouseManagement.Api.ViewModels;

namespace WarehouseManagement.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;
    private readonly SupplierService _supplierService;
    private readonly IMapper _mapper;

    public ProductsController(
        ProductService productService,
        SupplierService supplierService,
        IMapper mapper)
    {
        _productService = productService;
        _supplierService = supplierService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool onlyAvailable = false)
    {
        var products = await _productService.GetAllAsync(onlyAvailable);

        var viewModels =
            _mapper.Map<List<ProductViewModel>>(products);

        return Ok(viewModels);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        var viewModel =
            _mapper.Map<ProductViewModel>(product);

        return Ok(viewModel);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? name,
        [FromQuery] string? supplier)
    {
        if (string.IsNullOrWhiteSpace(name) &&
            string.IsNullOrWhiteSpace(supplier))
        {
            return BadRequest(
                "At least one search parameter is required.");
        }

        var products = await _productService.SearchAsync(
            name,
            supplier);

        var viewModels =
            _mapper.Map<List<ProductViewModel>>(products);

        return Ok(viewModels);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request)
    {
        if (await _productService.SkuExistsAsync(request.SKU))
        {
            return BadRequest(
                "A product with this SKU already exists.");
        }

        var product =
            await _productService.CreateAsync(request);

        var viewModel =
            _mapper.Map<ProductViewModel>(product);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            viewModel
        );
    }

    [HttpPost("{id}/quantity")]
    public async Task<IActionResult> UpdateQuantity(
        [FromRoute] Guid id,
        [FromBody] UpdateProductQuantityRequest request)
    {
        if (request.QuantityInStock < 0)
        {
            return BadRequest(
                "Quantity cannot be negative.");
        }

        var product =
            await _productService.UpdateQuantityAsync(
                id,
                request.QuantityInStock);

        if (product is null)
        {
            return NotFound();
        }

        var viewModel =
            _mapper.Map<ProductViewModel>(product);

        return Ok(viewModel);
    }

    [HttpPost("{id}/price")]
    public async Task<IActionResult> UpdatePrice(
        [FromRoute] Guid id,
        [FromBody] UpdateProductPriceRequest request)
    {
        if (request.Price <= 0)
        {
            return BadRequest(
                "Price must be greater than 0.");
        }

        var product =
            await _productService.UpdatePriceAsync(
                id,
                request.Price);

        if (product is null)
        {
            return NotFound();
        }

        var viewModel =
            _mapper.Map<ProductViewModel>(product);

        return Ok(viewModel);
    }

    [HttpPost("{id}/image")]
    public async Task<IActionResult> UploadImage(
        [FromRoute] Guid id,
        [FromForm] IFormFile file)
    {
        var product =
            await _productService.GetByIdAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        if (file is null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        var allowedExtensions = new[]
        {
            ".jpg",
            ".jpeg",
            ".png"
        };

        var extension = Path
            .GetExtension(file.FileName)
            .ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(
                "Only JPG and PNG files are allowed.");
        }

        if (file.Length > 2 * 1024 * 1024)
        {
            return BadRequest(
                "File size must not exceed 2 MB.");
        }

        var uploadsFolder = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "uploads"
        );

        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(
            uploadsFolder,
            fileName);

        using (var stream = new FileStream(
            filePath,
            FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var productImage =
            await _productService.AddImageAsync(
                id,
                fileName,
                $"/uploads/{fileName}");

        if (productImage is null)
        {
            return NotFound();
        }

        return Ok(productImage);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id)
    {
        var product =
            await _productService.ArchiveAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        var viewModel =
            _mapper.Map<ProductViewModel>(product);

        return Ok(viewModel);
    }

    [HttpGet("server-time")]
    public IActionResult GetServerTime(
        [FromHeader(Name = "Accept-Language")]
        string? language)
    {
        var supportedLanguages = new[]
        {
            "en-US",
            "fr-FR",
            "ar-LB"
        };

        if (string.IsNullOrWhiteSpace(language) ||
            !supportedLanguages.Contains(language))
        {
            language = "en-US";
        }

        var culture = new CultureInfo(language);

        var formattedDate =
            DateTime.Now.ToString("F", culture);

        return Ok(new
        {
            language,
            serverTime = formattedDate
        });
    }

    [HttpPost("{id}/assign-supplier/{supplierId}")]
    public async Task<IActionResult> AssignSupplier(
        [FromRoute] Guid id,
        [FromRoute] Guid supplierId)
    {
        var product =
            await _productService.GetByIdAsync(id);

        if (product is null)
        {
            return NotFound("Product not found.");
        }

        var supplier =
            await _supplierService.GetByIdAsync(supplierId);

        if (supplier is null)
        {
            return NotFound("Supplier not found.");
        }

        if (product.IsArchived)
        {
            return BadRequest(
                "Archived products cannot be assigned to a supplier.");
        }

        var updatedProduct =
            await _productService.AssignSupplierAsync(
                id,
                supplier);

        var viewModel =
            _mapper.Map<ProductViewModel>(updatedProduct);

        return Ok(viewModel);
    }
}