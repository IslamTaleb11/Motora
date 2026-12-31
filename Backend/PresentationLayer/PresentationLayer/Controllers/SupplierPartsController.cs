using BusinessLayer.Authorization;
using BusinessLayer.DTOs.SupplierParts;
using BusinessLayer.Enums;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/SupplierParts")]
public class SupplierPartsController : ControllerBase
{
    private readonly SupplierPartService _service;

    public SupplierPartsController(SupplierPartService service)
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
    [Authorize(Policy = Permissions.SupplierPartsView)]
    public async Task<IActionResult> GetAll([FromQuery] SupplierPartQueryDTO query)
    {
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
    [Authorize(Policy = Permissions.SupplierPartsExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var result = await _service.GetPagedAsync(new SupplierPartQueryDTO
        {
            PageNumber = 1,
            PageSize = int.MaxValue
        });

        var bytes = CsvExportHelper.Build(
            new[]
            {
                "SupplierPartId", "SupplierId", "SupplierName", "PartId", "PartName", "SKU",
                "SupplierPartNumber", "CategoryId", "CategoryName", "BrandId", "BrandName",
                "CostPrice", "SellingPrice", "IsActive", "CreatedAt", "UpdatedAt"
            },
            result.Items,
            item => new[]
            {
                item.SupplierPartId.ToString(),
                item.SupplierId.ToString(),
                item.SupplierName,
                item.PartId.ToString(),
                item.PartName,
                item.SKU,
                item.SupplierPartNumber ?? string.Empty,
                item.CategoryId.ToString(),
                item.CategoryName,
                item.BrandId.ToString(),
                item.BrandName,
                item.CostPrice.ToString(),
                item.SellingPrice.ToString(),
                item.IsActive ? "true" : "false",
                CsvExportHelper.FormatDate(item.CreatedAt),
                CsvExportHelper.FormatDate(item.UpdatedAt)
            });

        return File(bytes, "text/csv", "supplier-parts.csv");
    }

    [HttpGet("Search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SupplierPartsView)]
    public async Task<IActionResult> Search([FromQuery] SupplierPartSearchDTO query)
    {
        if (string.IsNullOrWhiteSpace(query.SearchTerm))
            return BadRequest(new { Message = "SearchTerm is required." });

        return Ok(await _service.SearchAsync(query));
    }

    [HttpGet("AvailableParts/Search")]
    [SwaggerOperation(Summary = "SearchAvailableParts endpoint", Description = "Executes the SearchAvailableParts endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SupplierPartsView)]
    public async Task<IActionResult> SearchAvailableParts([FromQuery] SupplierPartSearchDTO query)
    {
        if (string.IsNullOrWhiteSpace(query.SearchTerm))
            return BadRequest(new { Message = "SearchTerm is required." });

        return Ok(await _service.SearchAvailablePartsAsync(query));
    }

    [HttpPost("CreatePartAndLink")]
    [SwaggerOperation(Summary = "CreatePartAndLink endpoint", Description = "Executes the CreatePartAndLink endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SupplierPartsCreate)]
    public async Task<IActionResult> CreatePartAndLink([FromBody] CreatePartAndLinkDTO dto)
    {
        var result = await _service.CreatePartAndLinkAsync(dto);
        return ToActionResult(result, "Supplier part created.", StatusCodes.Status201Created);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "LinkExistingPart endpoint", Description = "Executes the LinkExistingPart endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SupplierPartsLink)]
    public async Task<IActionResult> LinkExistingPart([FromBody] SupplierPartCreateDTO dto)
    {
        var result = await _service.LinkExistingPartAsync(dto);
        return ToActionResult(result, "Part linked to supplier.", StatusCodes.Status201Created);
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SupplierPartsView)]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { Message = "Invalid supplier part id." });

        var result = await _service.GetDetailsAsync(id);
        return result is null
            ? NotFound(new { Message = "Supplier part not found." })
            : Ok(result);
    }

    [HttpPut("{id:int}")]
    [SwaggerOperation(Summary = "Update endpoint", Description = "Executes the Update endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SupplierPartsEdit)]
    public async Task<IActionResult> Update(int id, [FromBody] SupplierPartUpdateDTO dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result.Status switch
        {
            SupplierPartOperationStatus.Success => Ok(new { Message = "Supplier part updated." }),
            SupplierPartOperationStatus.NotFound => NotFound(new { Message = "Supplier part not found." }),
            _ => StatusCode(500, new { Message = "Failed to update supplier part." })
        };
    }

    [HttpPatch("{id:int}/Deactivate")]
    [SwaggerOperation(Summary = "Deactivate endpoint", Description = "Executes the Deactivate endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SupplierPartsDeactivate)]
    public async Task<IActionResult> Deactivate(int id)
    {
        var result = await _service.DeactivateAsync(id);
        return result.Status switch
        {
            SupplierPartOperationStatus.Success => Ok(new { Message = "Supplier part deactivated." }),
            SupplierPartOperationStatus.NotFound => NotFound(new { Message = "Supplier part not found." }),
            SupplierPartOperationStatus.AlreadyInactive => Ok(new { Message = "Supplier part is already inactive." }),
            _ => StatusCode(500, new { Message = "Failed to deactivate supplier part." })
        };
    }

    [HttpPatch("{id:int}/Reactivate")]
    [SwaggerOperation(Summary = "Reactivate endpoint", Description = "Executes the Reactivate endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SupplierPartsReactivate)]
    public async Task<IActionResult> Reactivate(int id)
    {
        var result = await _service.ReactivateAsync(id);
        return result.Status switch
        {
            SupplierPartOperationStatus.Success => Ok(new { Message = "Supplier part reactivated." }),
            SupplierPartOperationStatus.NotFound => NotFound(new { Message = "Supplier part not found." }),
            SupplierPartOperationStatus.AlreadyActive => Ok(new { Message = "Supplier part is already active." }),
            SupplierPartOperationStatus.InvalidReference =>
                Conflict(new { Message = "The supplier and part must both be active." }),
            _ => StatusCode(500, new { Message = "Failed to reactivate supplier part." })
        };
    }

    private IActionResult ToActionResult(
        SupplierPartOperationResult result, string successMessage, int successStatusCode)
    {
        return result.Status switch
        {
            SupplierPartOperationStatus.Success =>
                StatusCode(successStatusCode, result.Details),
            SupplierPartOperationStatus.AlreadyLinked =>
                Conflict(new { Message = "This part is already linked to the supplier." }),
            SupplierPartOperationStatus.InvalidReference =>
                BadRequest(new { Message = "The supplier, part, category, or brand is invalid or inactive." }),
            SupplierPartOperationStatus.DuplicateSku =>
                Conflict(new { Message = "A part with this SKU already exists." }),
            SupplierPartOperationStatus.DuplicateBarcode =>
                Conflict(new { Message = "A part with this barcode already exists." }),
            SupplierPartOperationStatus.Conflict =>
                Conflict(new { Message = "The supplier-part relationship already exists." }),
            _ => StatusCode(500, new { Message = successMessage })
        };
    }
}
