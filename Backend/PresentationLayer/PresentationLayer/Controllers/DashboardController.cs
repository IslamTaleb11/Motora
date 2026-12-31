using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Dashboard;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;
using Shared.Enums;

namespace PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _service;

        public DashboardController(DashboardService service)
        {
            _service = service;
        }

        [HttpGet("summary")]
        [SwaggerOperation(Summary = "Summary endpoint", Description = "Executes the Summary endpoint.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Policy = Permissions.DashboardView)]
        public async Task<IActionResult> Summary([FromQuery] SummaryStatisticsRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Admin and Manager see the full workshop dashboard (V1 parity);
            // only Mechanics are scoped to their own assignments.
            var scopedEmployeeId = User.IsInRole(nameof(RoleEnum.Mechanic))
                ? AuthenticatedUserClaims.GetEmployeeId(User)
                : null;
            var result = await _service.GetDashboardSummaryAsync(request, scopedEmployeeId);
            return Ok(result);
        }

        [HttpGet("charts-activity")]
        [SwaggerOperation(Summary = "ChartsActivity endpoint", Description = "Executes the ChartsActivity endpoint.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Policy = Permissions.DashboardView)]
        public async Task<IActionResult> ChartsActivity([FromQuery] SummaryStatisticsRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var scopedEmployeeId = User.IsInRole(nameof(RoleEnum.Mechanic))
                ? AuthenticatedUserClaims.GetEmployeeId(User)
                : null;
            var result = await _service.GetDashboardChartsActivityAsync(request, scopedEmployeeId);
            return Ok(result);
        }
    }
}
