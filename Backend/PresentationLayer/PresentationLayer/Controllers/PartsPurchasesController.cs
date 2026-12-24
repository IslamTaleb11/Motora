using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Parts;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;
using Shared.Enums;
using System.Security.Claims;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/parts-purchases")]
public class PartsPurchasesController : ControllerBase
{
    private readonly PartsPurchaseService _service;

    public PartsPurchasesController(PartsPurchaseService service)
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
    [Authorize(Policy = Permissions.PartsPurchasesView)]
    public async Task<IActionResult> GetAll([FromQuery] PartsPurchaseQueryDTO query)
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
    [Authorize(Policy = Permissions.PartsPurchasesExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var result = await _service.GetPagedAsync(new PartsPurchaseQueryDTO
        {
            PageNumber = 1,
            PageSize = int.MaxValue
        });

        var bytes = CsvExportHelper.Build(
            new[]
            {
                "Id", "PurchaseNumber", "Supplier", "PurchaseDate", "NumberOfItems",
                "TotalQuantity", "TotalAmount", "Status", "PaymentStatus", "Notes"
            },
            result.Items,
            purchase => new[]
            {
                purchase.Id.ToString(),
                purchase.PurchaseNumber,
                purchase.SupplierName,
                purchase.PurchaseDate.ToString("yyyy-MM-dd"),
                purchase.NumberOfItems.ToString(),
                purchase.TotalQuantity.ToString(),
                purchase.TotalAmount.ToString(),
                purchase.Status.ToString(),
                purchase.PaymentStatus.ToString(),
                purchase.Notes ?? string.Empty
            });

        return File(bytes, "text/csv", "parts-purchases.csv");
    }

    [HttpGet("Search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartsPurchasesView)]
    public async Task<IActionResult> Search([FromQuery] PartsPurchaseSearchDTO query)
    {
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
    [Authorize(Policy = Permissions.PartsPurchasesView)]
    public async Task<IActionResult> Statistics()
    {
        return Ok(await _service.GetStatisticsAsync());
    }

    [HttpGet("{id:int}/items")]
    [SwaggerOperation(Summary = "GetItems endpoint", Description = "Executes the GetItems endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartsPurchasesView)]
    public async Task<IActionResult> GetItems(int id)
    {
        return Ok(await _service.GetItemsByPurchaseIdAsync(id));
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartsPurchasesView)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetDetailsAsync(id);
        return result is null
            ? NotFound(new { Message = "Parts purchase not found." })
            : Ok(result);
    }

    [HttpPut("{id:int}/Receive")]
    [SwaggerOperation(Summary = "Receive endpoint", Description = "Executes the Receive endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize]
    [Authorize(Policy = Permissions.PartsPurchasesManage)]
    public async Task<IActionResult> Receive(int id)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { Message = "Invalid user." });

        var response = await _service.ReceiveAsync(id, userId);
        return response switch
        {
            PartsPurchaseOperationResponse.Success => Ok(new { Message = "Purchase received." }),
            PartsPurchaseOperationResponse.NotFound => NotFound(new { Message = "Parts purchase not found." }),
            PartsPurchaseOperationResponse.InvalidState =>
                Conflict(new { Message = "Only pending purchases can be received." }),
            _ => StatusCode(500, new { Message = "Failed to receive purchase." })
        };
    }

    [HttpPut("{id:int}/Cancel")]
    [SwaggerOperation(Summary = "Cancel endpoint", Description = "Executes the Cancel endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartsPurchasesManage)]
    public async Task<IActionResult> Cancel(int id)
    {
        var response = await _service.CancelAsync(id);
        return response switch
        {
            PartsPurchaseOperationResponse.Success => Ok(new { Message = "Purchase cancelled." }),
            PartsPurchaseOperationResponse.NotFound => NotFound(new { Message = "Parts purchase not found." }),
            PartsPurchaseOperationResponse.InvalidState =>
                Conflict(new { Message = "Only pending purchases can be cancelled." }),
            _ => StatusCode(500, new { Message = "Failed to cancel purchase." })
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
    [Authorize(Policy = Permissions.PartsPurchasesManage)]
    public async Task<IActionResult> Update(int id, [FromBody] PartsPurchaseUpdateDTO dto)
    {
        var response = await _service.UpdateAsync(id, dto);
        return response switch
        {
            PartsPurchaseOperationResponse.Success => Ok(new { Message = "Purchase updated." }),
            PartsPurchaseOperationResponse.NotFound => NotFound(new { Message = "Parts purchase not found." }),
            PartsPurchaseOperationResponse.SupplierNotFound =>
                NotFound(new { Message = "Supplier not found or inactive." }),
            PartsPurchaseOperationResponse.InvalidState =>
                Conflict(new { Message = "Only pending purchases can be updated." }),
            _ => StatusCode(500, new { Message = "Failed to update purchase." })
        };
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize]
    [Authorize(Policy = Permissions.PartsPurchasesManage)]
    public async Task<IActionResult> Create([FromBody] PartsPurchaseCreateDTO dto)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { Message = "Invalid user." });

        var (response, result) = await _service.CreateAsync(dto, userId);

        return response switch
        {
            PartsPurchaseResponse.Success => StatusCode(StatusCodes.Status201Created, result),
            PartsPurchaseResponse.InvalidRequest =>
                BadRequest(new { Message = "The purchase request is invalid." }),
            PartsPurchaseResponse.SupplierNotFound =>
                NotFound(new { Message = "Supplier not found or inactive." }),
            PartsPurchaseResponse.PartNotFound =>
                NotFound(new { Message = "One or more parts were not found." }),
            PartsPurchaseResponse.CategoryOrBrandNotFound =>
                NotFound(new { Message = "One or more categories or brands were not found or are inactive." }),
            PartsPurchaseResponse.DuplicateSku =>
                Conflict(new { Message = "One or more part SKUs already exist." }),
            PartsPurchaseResponse.TotalMismatch =>
                BadRequest(new { Message = "TotalAmount does not match the calculated purchase total." }),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                new { Message = "Failed to create parts purchase." })
        };
    }
}
