using BusinessLayer.Authorization;
using BusinessLayer.DTOs.PaymentMethods;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/payment-methods")]
public class PaymentMethodsController : ControllerBase
{
    private readonly PaymentMethodService _service;

    public PaymentMethodsController(PaymentMethodService service)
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
    [Authorize(Policy = Permissions.PaymentMethodsView)]
    public async Task<IActionResult> GetAll([FromQuery] bool? isActive)
    {
        var items = await _service.GetAllAsync(isActive);
        return Ok(items);
    }

    [HttpGet("active")]
    [SwaggerOperation(Summary = "GetActive endpoint", Description = "Executes the GetActive endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PaymentMethodsView)]
    public async Task<IActionResult> GetActive()
    {
        var items = await _service.GetActiveAsync();
        return Ok(items);
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PaymentMethodsView)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var items = await _service.GetAllAsync(null);

        var bytes = CsvExportHelper.Build(
            new[] { "Id", "Name", "Description", "IsActive", "CreatedAt", "UpdatedAt" },
            items,
            method => new[]
            {
                method.Id.ToString(),
                method.Name,
                method.Description ?? string.Empty,
                method.IsActive ? "true" : "false",
                CsvExportHelper.FormatDate(method.CreatedAt),
                CsvExportHelper.FormatDate(method.UpdatedAt)
            });

        return File(bytes, "text/csv", "payment-methods.csv");
    }

    [HttpGet("statistics")]
    [SwaggerOperation(Summary = "GetStatistics endpoint", Description = "Executes the GetStatistics endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PaymentMethodsView)]
    public async Task<IActionResult> GetStatistics()
    {
        var stats = await _service.GetStatisticsAsync();
        return Ok(stats);
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PaymentMethodsView)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null
            ? NotFound(new { Message = "Payment method not found." })
            : Ok(item);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PaymentMethodsManage)]
    public async Task<IActionResult> Create([FromBody] PaymentMethodCreateDTO dto)
    {
        var (response, paymentMethod) = await _service.CreateAsync(dto);

        return response switch
        {
            PaymentMethodResponse.Success =>
                CreatedAtAction(nameof(GetById), new { id = paymentMethod!.Id }, paymentMethod),
            PaymentMethodResponse.InvalidName =>
                BadRequest(new { Message = "Name is required." }),
            PaymentMethodResponse.DuplicateName =>
                Conflict(new { Message = "A payment method with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to create payment method." })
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
    [Authorize(Policy = Permissions.PaymentMethodsManage)]
    public async Task<IActionResult> Update(int id, [FromBody] PaymentMethodUpdateDTO dto)
    {
        var (response, paymentMethod) = await _service.UpdateAsync(id, dto);

        return response switch
        {
            PaymentMethodResponse.Success => Ok(paymentMethod),
            PaymentMethodResponse.InvalidName =>
                BadRequest(new { Message = "Name is required." }),
            PaymentMethodResponse.NotFound =>
                NotFound(new { Message = "Payment method not found." }),
            PaymentMethodResponse.DuplicateName =>
                Conflict(new { Message = "A payment method with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to update payment method." })
        };
    }

    [HttpPatch("{id:int}/status")]
    [SwaggerOperation(Summary = "UpdateStatus endpoint", Description = "Executes the UpdateStatus endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PaymentMethodsManage)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] PaymentMethodStatusUpdateDTO dto)
    {
        var (response, paymentMethod) = await _service.UpdateStatusAsync(id, dto.IsActive);

        return response switch
        {
            PaymentMethodResponse.Success => Ok(paymentMethod),
            PaymentMethodResponse.NotFound =>
                NotFound(new { Message = "Payment method not found." }),
            _ => StatusCode(500, new { Message = "Failed to update payment method status." })
        };
    }
}
