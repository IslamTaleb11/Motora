using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Parts;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/parts")]
public class PartsController : ControllerBase
{
    private readonly PartService _service;

    public PartsController(PartService service)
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
    [Authorize(Policy = Permissions.PartsView)]
    public async Task<IActionResult> GetAll([FromQuery] PartQueryDTO query)
    {
        var result = await _service.GetPagedAsync(query);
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
    [Authorize(Policy = Permissions.PartsExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var result = await _service.GetPagedAsync(new PartQueryDTO
        {
            PageNumber = 1,
            PageSize = int.MaxValue,
            IncludeInactive = true
        });

        var bytes = CsvExportHelper.Build(
            new[]
            {
                "Id", "SKU", "Name", "Category", "Brand", "CostPrice", "SellingPrice",
                "QuantityInStock", "MinimumStock", "Location", "Barcode", "Description",
                "IsActive", "CreatedAt", "UpdatedAt"
            },
            result.Data,
            part => new[]
            {
                part.Id.ToString(),
                part.Sku,
                part.Name,
                part.CategoryName,
                part.BrandName,
                part.CostPrice.ToString(),
                part.SellingPrice.ToString(),
                part.QuantityInStock.ToString(),
                part.MinimumStock.ToString(),
                part.Location ?? string.Empty,
                part.Barcode ?? string.Empty,
                part.Description ?? string.Empty,
                part.IsActive ? "true" : "false",
                CsvExportHelper.FormatDate(part.CreatedAt),
                CsvExportHelper.FormatDate(part.UpdatedAt)
            });

        return File(bytes, "text/csv", "parts.csv");
    }
}
