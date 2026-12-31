using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Dashboard;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Helpers;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/mechanic-dashboard")]
public sealed class MechanicDashboardController : ControllerBase
{
    private readonly MechanicDashboardService _service;

    public MechanicDashboardController(MechanicDashboardService service)
    {
        _service = service;
    }

    [HttpGet("stats")]
    [Authorize(Policy = Permissions.DashboardView)]
    [Authorize(Roles = nameof(RoleEnum.Mechanic))]
    public async Task<IActionResult> GetStats()
    {
        var employeeId = AuthenticatedUserClaims.GetEmployeeId(User);
        if (!employeeId.HasValue)
            return Unauthorized(new { Message = "Authenticated employee is required." });

        return Ok(await _service.GetStatsAsync(employeeId.Value));
    }

    [HttpGet("active-repair-orders")]
    [Authorize(Policy = Permissions.DashboardView)]
    [Authorize(Roles = nameof(RoleEnum.Mechanic))]
    public async Task<IActionResult> GetActiveRepairOrders()
    {
        var employeeId = AuthenticatedUserClaims.GetEmployeeId(User);
        if (!employeeId.HasValue)
            return Unauthorized(new { Message = "Authenticated employee is required." });

        return Ok(await _service.GetActiveRepairOrdersAsync(employeeId.Value));
    }
}
