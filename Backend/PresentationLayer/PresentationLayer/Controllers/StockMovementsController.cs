using BusinessLayer.Authorization;
using BusinessLayer.DTOs.StockMovements;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;

namespace PresentationLayer.Controllers;

[ApiController]
[Route("api/StockMovements")]
[Authorize]
public class StockMovementsController : ControllerBase
{
    private readonly StockMovementService _service;

    public StockMovementsController(StockMovementService service)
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
    [Authorize(Policy = Permissions.StockMovementsView)]
    public async Task<IActionResult> GetAll([FromQuery] StockMovementQueryDTO query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        return Ok(await _service.GetPagedAsync(query));
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.StockMovementsExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var result = await _service.GetPagedAsync(new StockMovementQueryDTO
        {
            PageNumber = 1,
            PageSize = int.MaxValue
        });

        var bytes = CsvExportHelper.Build(
            new[]
            {
                "Id", "PartId", "PartName", "SKU", "MovementType", "ReferenceType", "ReferenceId",
                "Quantity", "QuantityBefore", "QuantityAfter", "MovementDate",
                "CreatedById", "CreatedByName", "Reason"
            },
            result.Items,
            movement => new[]
            {
                movement.Id.ToString(),
                movement.PartId.ToString(),
                movement.PartName,
                movement.SKU,
                movement.MovementType.ToString(),
                movement.ReferenceType?.ToString() ?? string.Empty,
                movement.ReferenceId?.ToString() ?? string.Empty,
                movement.Quantity.ToString(),
                movement.QuantityBefore.ToString(),
                movement.QuantityAfter.ToString(),
                CsvExportHelper.FormatDate(movement.MovementDate),
                movement.CreatedById?.ToString() ?? string.Empty,
                movement.CreatedByName ?? string.Empty,
                movement.Reason ?? string.Empty
            });

        return File(bytes, "text/csv", "stock-movements.csv");
    }

    [HttpGet("Search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.StockMovementsView)]
    public async Task<IActionResult> Search([FromQuery] StockMovementSearchDTO query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (string.IsNullOrWhiteSpace(query.SearchTerm))
            return BadRequest(new { Message = "SearchTerm is required." });

        return Ok(await _service.SearchAsync(query));
    }

    [HttpGet("Statistics")]
    [SwaggerOperation(Summary = "Statistics endpoint", Description = "Executes the Statistics endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.StockMovementsView)]
    public async Task<IActionResult> Statistics()
    {
        return Ok(await _service.GetStatisticsAsync());
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.StockMovementsView)]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { Message = "Invalid stock movement id." });

        var result = await _service.GetDetailsAsync(id);
        return result is null
            ? NotFound(new { Message = "Stock movement not found." })
            : Ok(result);
    }
}
