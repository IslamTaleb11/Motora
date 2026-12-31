using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Payrolls;
using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/payrolls")]
public sealed class PayrollsController : ControllerBase
{
    private readonly PayrollService _service;

    public PayrollsController(PayrollService service)
    {
        _service = service;
    }

    [HttpPost]
    [SwaggerOperation(Summary = "CreatePayroll endpoint", Description = "Creates a payroll for a completed workshop-local month.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PayrollGenerate)]
    public async Task<IActionResult> CreatePayroll([FromBody] PayrollCreateDTO request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var created = await _service.CreatePayroll(request.PeriodStart);
            if (!created)
            {
                return StatusCode(500, new { Message = "Failed to create payroll." });
            }

            var periodEnd = request.PeriodStart.AddMonths(1).AddDays(-1);
            return Ok(new
            {
                Message = "Payroll created successfully.",
                PeriodStart = request.PeriodStart,
                PeriodEnd = periodEnd,
            });
        }
        catch (PayrollPeriodException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
