using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Employees;
using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/repair-order-employee-earnings")]
public sealed class RepairOrderEmployeeEarningController : ControllerBase
{
    private readonly RepairOrderEmployeeEarningService _service;

    public RepairOrderEmployeeEarningController(RepairOrderEmployeeEarningService service)
    {
        _service = service;
    }

    [HttpPost("calculate")]
    [SwaggerOperation(Summary = "CalculateEarnings endpoint", Description = "Executes the CalculateEarnings endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PayrollGenerate)]
    public async Task<IActionResult> CalculateEarnings(
        [FromBody] CalculateEmployeeEarningsRequestDTO request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var periodStart = request.GetPeriodStart();
        if (!periodStart.HasValue)
        {
            return BadRequest(new { Message = "A period start is required." });
        }

        try
        {
            var result = await _service.CalculateEarningsAsync(periodStart.Value);
            return Ok(result);
        }
        catch (PayrollPeriodException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
