using BusinessLayer.Authorization;
using BusinessLayer.Services;
using BusinessLayer.DTOs.RepairOrderInvoices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;
using Shared.Enums;
namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/repair-order-invoices")]
public sealed class RepairOrderInvoiceController : ControllerBase
{
    private readonly RepairOrderInvoiceService _service;
    private readonly VehicleRepairService _vehicleRepairService;

    public RepairOrderInvoiceController(RepairOrderInvoiceService service, VehicleRepairService vehicleRepairService)
    {
        _service = service;
        _vehicleRepairService = vehicleRepairService;
    }

    [HttpPost()]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InvoicesCreate)]
    public async Task<IActionResult> Create(int repairOrderId)
    {
        var checkResult = await _vehicleRepairService.ApplyChecks(repairOrderId);
        if (checkResult != VehicleRepairResponse.Success)
        {
            return checkResult switch
            {
                VehicleRepairResponse.RepairOrderNotFound => NotFound("Repair order not found."),
                VehicleRepairResponse.VehicleRepairNotFoundOrInProgress =>
                    BadRequest("Vehicle repair was not found or is not in progress."),
                VehicleRepairResponse.ActiveWorkSessionsExist =>
                    BadRequest("Active work sessions still exist."),
                VehicleRepairResponse.PendingAdditionalHoursExist =>
                    BadRequest("Additional-hours requests are awaiting manager review."),
                VehicleRepairResponse.ActiveStockReservationsExist =>
                    BadRequest("Active stock reservations still exist."),
                VehicleRepairResponse.Failed =>
                    StatusCode(500, "The vehicle repair checks failed."),
                _ => StatusCode(500, "An unexpected error occurred.")
            };
        }

        var createResult = await _service.CreateRepairOrderInvoiceAsync(repairOrderId);

        return createResult
            ? Ok()
            : StatusCode(500, "Failed to create repair order invoice.");
    }

    [HttpGet("{invoiceId:int}")]
    [SwaggerOperation(Summary = "Get endpoint", Description = "Executes the Get endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InvoicesView)]
    public async Task<IActionResult> Get(int invoiceId)
    {
        var invoice = await _service.GetInvoiceDetails(invoiceId);

        return invoice is null
            ? NotFound("Repair order invoice not found.")
            : Ok(invoice);
    }

    [HttpGet("repair-order/{repairOrderId:int}")]
    [SwaggerOperation(Summary = "GetByRepairOrder endpoint", Description = "Returns the invoice details for a repair order.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InvoicesView)]
    public async Task<IActionResult> GetByRepairOrder(int repairOrderId)
    {
        var invoice = await _service.GetInvoiceDetailsByRepairOrderId(repairOrderId);

        return invoice is null
            ? NotFound("Repair order invoice not found.")
            : Ok(invoice);
    }

    [HttpGet("completed")]
    [SwaggerOperation(Summary = "GetCompletedInvoices endpoint", Description = "Executes the GetCompletedInvoices endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InvoicesView)]
    public async Task<IActionResult> GetCompletedInvoices(
        [FromQuery] CompletedRepairInvoicesQueryDTO query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        return Ok(await _service.GetCompletedAsync(query));
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InvoicesExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var result = await _service.GetCompletedAsync(new CompletedRepairInvoicesQueryDTO
        {
            PageNumber = 1,
            PageSize = int.MaxValue
        });

        var bytes = CsvExportHelper.Build(
            new[]
            {
                "InvoiceId", "InvoiceNumber", "InvoiceDate", "TotalAmount", "PaymentStatus",
                "PaymentMethod", "VehicleRepairId", "RepairOrderId", "RepairOrderNumber",
                "CompletionDate", "CustomerId", "CustomerName", "CustomerPhone",
                "VehicleId", "VehicleMake", "VehicleModel", "VehicleRegistrationNumber"
            },
            result.Data,
            invoice => new[]
            {
                invoice.InvoiceId.ToString(),
                invoice.InvoiceNumber,
                CsvExportHelper.FormatDate(invoice.InvoiceDate),
                invoice.TotalAmount.ToString(),
                invoice.PaymentStatus.ToString(),
                invoice.PaymentMethod ?? string.Empty,
                invoice.VehicleRepairId.ToString(),
                invoice.RepairOrderId.ToString(),
                invoice.RepairOrderNumber,
                CsvExportHelper.FormatDate(invoice.CompletionDate),
                invoice.CustomerId.ToString(),
                invoice.CustomerName,
                invoice.CustomerPhone,
                invoice.VehicleId.ToString(),
                invoice.VehicleMake,
                invoice.VehicleModel,
                invoice.VehicleRegistrationNumber
            });

        return File(bytes, "text/csv", "completed-repair-invoices.csv");
    }

    [HttpGet("completed/statistics")]
    [SwaggerOperation(Summary = "GetCompletedInvoicesStatistics endpoint", Description = "Executes the GetCompletedInvoicesStatistics endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InvoicesView)]
    public async Task<IActionResult> GetCompletedInvoicesStatistics()
    {
        return Ok(await _service.GetCompletedStatisticsAsync());
    }

}
