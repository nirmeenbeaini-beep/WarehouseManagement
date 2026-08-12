using Microsoft.AspNetCore.Mvc;
using WarehouseManagement.Api.Contracts;
using WarehouseManagement.Api.Services;
using AutoMapper;
using WarehouseManagement.Api.ViewModels;

namespace WarehouseManagement.Api.Controllers;

[ApiController]
[Route("api/suppliers")]
public class SuppliersController : ControllerBase
{
    private readonly SupplierService _supplierService;
    private readonly IMapper _mapper;

    public SuppliersController(
        SupplierService supplierService,
        IMapper mapper)
    {
        _supplierService = supplierService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var suppliers = await _supplierService.GetAllAsync();

        var viewModels =
            _mapper.Map<List<SupplierViewModel>>(suppliers);

        return Ok(viewModels);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var supplier = await _supplierService.GetByIdAsync(id);

        if (supplier is null)
        {
            return NotFound();
        }

        var viewModel =
            _mapper.Map<SupplierViewModel>(supplier);

        return Ok(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateSupplierRequest request)
    {
        var supplier =
            await _supplierService.CreateAsync(request);

        var viewModel =
            _mapper.Map<SupplierViewModel>(supplier);

        return CreatedAtAction(
            nameof(GetById),
            new { id = supplier.SupplierId },
            viewModel
        );
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deactivate(
        [FromRoute] Guid id)
    {
        var success =
            await _supplierService.DeactivateAsync(id);

        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
}