using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Payrolls;
using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/payroll-details")]
public sealed class PayrollDetailsController : ControllerBase
{
    private readonly PayrollDetailService _service;

    public PayrollDetailsController(PayrollDetailService service)
    {
        _service = service;
    }

    [HttpPost]
    [SwaggerOperation(Summary = "CreatePayrollDetails endpoint", Description = "Executes the CreatePayrollDetails endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PayrollGenerate)]
    public async Task<IActionResult> CreatePayrollDetails([FromQuery] DateOnly periodStart)
    {
        if (periodStart == DateOnly.MinValue || periodStart.Day != 1)
        {
            return BadRequest(new
            {
                Message = "Period start must be the first day of a valid month."
            });
        }

        try
        {
            var (success, response) = await _service.CreatePayrollDetailsAsync(periodStart);

            return response switch
            {
                PayrollDetailResponse.PayrollNotFound =>
                    NotFound(new { Message = "Payroll not found for the specified period start." }),
                PayrollDetailResponse.NoEmployeeEarnings =>
                    BadRequest(new { Message = "No employee earnings were found for the specified period." }),
                PayrollDetailResponse.Success when success =>
                    Ok(new { Message = "Payroll details created successfully." }),
                _ => StatusCode(500, new { Message = "Failed to create payroll details." })
            };
        }
        catch (PayrollPeriodException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpGet]
    [SwaggerOperation(Summary = "GetPayrollDetails endpoint", Description = "Executes the GetPayrollDetails endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PayrollView)]
    public async Task<IActionResult> GetPayrollDetails(
        [FromQuery] DateOnly periodStart,
        [FromQuery] PayrollDetailStatus? status = null,
        [FromQuery] string? searchTerm = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10
        )
    {
        if (periodStart == DateOnly.MinValue || periodStart.Day != 1)
        {
            return BadRequest(new
            {
                Message = "Period start must be the first day of a valid month."
            });
        }

        if (status.HasValue && !Enum.IsDefined(typeof(PayrollDetailStatus), status.Value))
        {
            return BadRequest(new
            {
                Message = "Invalid status value. Valid values are: Unpaid, Paid."
            });
        }
        var (success, response, details) = await _service.GetPayrollDetailsAsync(
            periodStart,
            status,
            searchTerm,
            page,
            pageSize,
            GetOwnershipEmployeeId(),
            AuthenticatedUserClaims.GetUserId(User));
        return response switch
        {
            PayrollDetailResponse.PayrollNotFound =>
                NotFound(new { Message = "Payroll not found for the specified period start." }),
            PayrollDetailResponse.NoEmployeeEarnings =>
                Ok(details),
            PayrollDetailResponse.Success when success => Ok(details),
            _ => StatusCode(500, new { Message = "Failed to retrieve payroll details." })
        };
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PayrollExport)]
    public async Task<IActionResult> ExportAllCsv(
        [FromQuery] DateOnly periodStart,
        [FromQuery] PayrollDetailStatus? status = null,
        [FromQuery] string? searchTerm = null)
    {
        if (periodStart == DateOnly.MinValue || periodStart.Day != 1)
        {
            return BadRequest(new
            {
                Message = "Period start must be the first day of a valid month."
            });
        }

        if (status.HasValue && !Enum.IsDefined(typeof(PayrollDetailStatus), status.Value))
        {
            return BadRequest(new
            {
                Message = "Invalid status value. Valid values are: Unpaid, Paid."
            });
        }

        var (_, response, firstPage) = await _service.GetPayrollDetailsAsync(
            periodStart,
            status,
            searchTerm,
            1,
            100,
            GetOwnershipEmployeeId(),
            AuthenticatedUserClaims.GetUserId(User));

        if (response == PayrollDetailResponse.PayrollNotFound)
            return NotFound(new { Message = "Payroll not found for the specified period start." });

        var allDetails = firstPage.Details.ToList();
        var totalPages = (int)Math.Ceiling(firstPage.TotalCount / 100.0);

        for (var page = 2; page <= totalPages; page++)
        {
            var (_, _, pageResult) = await _service.GetPayrollDetailsAsync(
                periodStart,
                status,
                searchTerm,
                page,
                100,
                GetOwnershipEmployeeId(),
                AuthenticatedUserClaims.GetUserId(User));
            allDetails.AddRange(pageResult.Details);
        }

        var bytes = CsvExportHelper.Build(
            new[]
            {
                "PayrollDetailId", "EmployeeId", "Employee", "CompensationType",
                "RepairEarnings", "MonthlySalary", "Bonus", "Deductions", "NetTotal", "Status"
            },
            allDetails,
            detail => new[]
            {
                detail.PayrollDetailId.ToString(),
                detail.EmployeeId.ToString(),
                detail.FullName,
                detail.CompensationType?.ToString() ?? string.Empty,
                detail.RepairEarnings.ToString(),
                detail.MonthlySalary.ToString(),
                detail.Bonus.ToString(),
                detail.Deductions.ToString(),
                detail.NetTotal.ToString(),
                detail.Status.ToString()
            });

        return File(bytes, "text/csv", $"payroll-details_{periodStart:yyyy-MM-dd}.csv");
    }

    [HttpGet("statistics")]
    [SwaggerOperation(Summary = "GetStatistics endpoint", Description = "Executes the GetStatistics endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PayrollView)]
    public async Task<IActionResult> GetStatistics([FromQuery] PayrollStatisticsQueryDTO request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var statistics = await _service.GetPayrollStatisticsAsync(request.PeriodStart!.Value,
            GetOwnershipEmployeeId(), AuthenticatedUserClaims.GetUserId(User));
        return Ok(statistics);
    }

    private int? GetOwnershipEmployeeId() =>
        User.IsInRole(nameof(RoleEnum.Mechanic))
            ? AuthenticatedUserClaims.GetEmployeeId(User)
            : null;
}
