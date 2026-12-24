using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Suppliers;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
using Shared.Enums;
using System.Text;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly SupplierService _service;

    public SuppliersController(SupplierService service)
    {
        _service = service;
    }

    [HttpGet]
    [SwaggerOperation(Summary = "GetAll endpoint", Description = "Executes the GetAll endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SuppliersView)]
    public async Task<IActionResult> GetAll([FromQuery] SupplierQueryDTO query)
    {
        var result = await _service.GetPagedAsync(query);
        return Ok(result);
    }

    [HttpGet("count")]
    [SwaggerOperation(Summary = "Count endpoint", Description = "Executes the Count endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SuppliersView)]
    public async Task<IActionResult> Count()
    {
        var result = await _service.GetCountsAsync();
        return Ok(result);
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SuppliersExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var suppliers = await _service.GetAllForExportAsync();

        static string Escape(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        var sb = new StringBuilder();
        sb.AppendLine("Id,Name,Phone,Email,Address,TaxNumber,Notes,IsActive,CreatedAt,UpdatedAt");

        foreach (var supplier in suppliers)
        {
            sb.AppendLine(string.Join(",",
                supplier.Id.ToString(),
                Escape(supplier.Name),
                Escape(supplier.Phone),
                Escape(supplier.Email),
                Escape(supplier.Address),
                Escape(supplier.TaxNumber),
                Escape(supplier.Notes),
                supplier.IsActive ? "true" : "false",
                Escape(supplier.CreatedAt.ToString("o")),
                Escape(supplier.UpdatedAt?.ToString("o"))
            ));
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", "suppliers.csv");
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SuppliersView)]
    public async Task<IActionResult> GetById(int id)
    {
        var supplier = await _service.GetByIdAsync(id);
        if (supplier is null)
            return NotFound(new { Message = "Supplier not found." });

        return Ok(supplier);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SuppliersManage)]
    public async Task<IActionResult> Create([FromBody] SupplierCreateDTO dto)
    {
        var (response, supplier) = await _service.CreateAsync(dto);

        return response switch
        {
            SupplierResponseEnum.enResponse.Success =>
                CreatedAtAction(nameof(GetById), new { id = supplier!.Id }, supplier),
            SupplierResponseEnum.enResponse.DuplicateTaxNumber =>
                Conflict(new { Message = $"A supplier with tax number '{dto.TaxNumber.Trim()}' already exists." }),
            _ => StatusCode(500, new { Message = "Failed to create supplier." })
        };
    }

    [HttpPut("{id:int}")]
    [SwaggerOperation(Summary = "Update endpoint", Description = "Executes the Update endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SuppliersManage)]
    public async Task<IActionResult> Update(int id, [FromBody] SupplierUpdateDTO dto)
    {
        var response = await _service.UpdateAsync(id, dto);

        return response switch
        {
            SupplierResponseEnum.enResponse.Success =>
                Ok(new { Message = "Supplier updated." }),
            SupplierResponseEnum.enResponse.NotFound =>
                NotFound(new { Message = "Supplier not found." }),
            SupplierResponseEnum.enResponse.DuplicateTaxNumber =>
                Conflict(new { Message = $"A supplier with tax number '{dto.TaxNumber.Trim()}' already exists." }),
            _ => StatusCode(500, new { Message = "Failed to update supplier." })
        };
    }

    [HttpPatch("{id:int}/activate")]
    [SwaggerOperation(Summary = "Activate endpoint", Description = "Executes the Activate endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SuppliersManage)]
    public Task<IActionResult> Activate(int id) => SetActive(id, true);

    [HttpPatch("{id:int}/deactivate")]
    [SwaggerOperation(Summary = "Deactivate endpoint", Description = "Executes the Deactivate endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SuppliersManage)]
    public Task<IActionResult> Deactivate(int id) => SetActive(id, false);

    private async Task<IActionResult> SetActive(int id, bool isActive)
    {
        var (response, changed) = await _service.SetActiveAsync(id, isActive);

        if (response == SupplierResponseEnum.enResponse.NotFound)
            return NotFound(new { Message = "Supplier not found." });

        if (response != SupplierResponseEnum.enResponse.Success)
            return StatusCode(500, new { Message = "Failed to update supplier status." });

        // Repeating the same status is a no-op, so say so instead of pretending a write happened.
        var message = changed
            ? (isActive ? "Supplier activated." : "Supplier deactivated.")
            : (isActive ? "Supplier is already active." : "Supplier is already inactive.");

        return Ok(new { Message = message });
    }
}
