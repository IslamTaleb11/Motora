using BusinessLayer.Authorization;
using BusinessLayer.DTOs.RepairOrderInvoices;
using BusinessLayer.DTOs.RepairOrderPayments;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/repair-orders-payments")]
public sealed class RepairOrderPaymentController : ControllerBase
{
    private readonly RepairOrderPaymentService _service;

    public RepairOrderPaymentController(RepairOrderPaymentService service)
    {
        _service = service;
    }

    [HttpPost("{invoiceId:int}/payment")]
    [SwaggerOperation(Summary = "RecordPayment endpoint", Description = "Executes the RecordPayment endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrderPaymentsRecord)]
    public async Task<IActionResult> RecordPayment(
        [FromBody] RecordInvoicePaymentDTO request)
    {

        var (result, invoice) = await _service.RecordFullPaymentAsync(request);

        return result switch
        {
            RecordInvoicePaymentResult.Success => Ok(invoice),
            RecordInvoicePaymentResult.InvoiceNotFound =>
                NotFound(new { Message = "Invoice not found." }),
            RecordInvoicePaymentResult.InvoiceCanceled =>
                BadRequest(new { Message = "A canceled invoice cannot be paid." }),
            RecordInvoicePaymentResult.InvoiceAlreadyPaid =>
                Conflict(new { Message = "The invoice has already been paid." }),
            RecordInvoicePaymentResult.PaymentMethodNotFound =>
                BadRequest(new { Message = "Payment method not found." }),
            _ => StatusCode(500, new { Message = "Failed to record invoice payment." })
        };
    }

    [HttpGet("customer/{customerId:int}")]
    [SwaggerOperation(Summary = "GetCustomerPayments endpoint", Description = "Gets paginated payments for a customer.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrderPaymentsView)]
    public async Task<IActionResult> GetCustomerPayments(
        int customerId, [FromQuery] CustomerPaymentsQueryDTO query)
    {
        if (customerId <= 0 || !ModelState.IsValid)
            return BadRequest(ModelState);

        return Ok(await _service.GetByCustomerAsync(customerId, query));
    }
}
