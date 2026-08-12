using Microsoft.AspNetCore.Mvc;
using WarehouseManagement.Api.Services;

namespace WarehouseManagement.Api.Controllers;

[ApiController]
[Route("api/dbfirst/products")]
public class DbFirstProductsController : ControllerBase
{
    private readonly DbFirstProductService _service;

    public DbFirstProductsController(DbFirstProductService service)
    {
        _service = service;
    }

    [HttpGet("by-supplier")]
    public async Task<IActionResult> GetBySupplier(
        [FromQuery] string supplierName,
        [FromQuery] bool descending = false)
    {
        if (string.IsNullOrWhiteSpace(supplierName))
        {
            return BadRequest("Supplier name is required.");
        }

        var products = await _service.GetProductsBySupplierAsync(
            supplierName,
            descending);

        return Ok(products);
    }

    [HttpGet("group-by-expiry-year")]
public async Task<IActionResult> GroupByExpiryYear()
{
    return Ok(await _service.GroupByExpiryYearAsync());
}

[HttpGet("group-by-expiry-year-country")]
public async Task<IActionResult> GroupByExpiryYearAndCountry()
{
    return Ok(await _service.GroupByExpiryYearAndCountryAsync());
}

[HttpGet("count")]
public async Task<IActionResult> GetTotalCount()
{
    return Ok(new
    {
        totalProducts = await _service.GetTotalCountAsync()
    });
}

[HttpGet("paged")]
public async Task<IActionResult> GetPagedProducts(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
{
    if (pageNumber < 1 || pageSize < 1)
    {
        return BadRequest(
            "pageNumber and pageSize must be greater than 0.");
    }

    var products = await _service.GetPagedProductsAsync(
        pageNumber,
        pageSize);

    return Ok(products);
}
}