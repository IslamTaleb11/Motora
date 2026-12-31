using BusinessLayer.Authorization;
using BusinessLayer.DTOs.RepairOrderServiceEmployeeWorkSessions;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Shared.Enums;
using PresentationLayer.Helpers;

namespace PresentationLayer.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class RepairOrderServiceEmployeeWorkSessionsController : Controller
    {
        private readonly RepairOrderServiceEmployeeWorkSessionsService _service;

        public RepairOrderServiceEmployeeWorkSessionsController(RepairOrderServiceEmployeeWorkSessionsService service)
        {
            _service = service;
        }

        [HttpPost("toggle")]
        [SwaggerOperation(Summary = "Toggle endpoint", Description = "Executes the Toggle endpoint.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Policy = Permissions.WorkSessionsStart)]
        public async Task<IActionResult> Toggle([FromBody] CreateRepairOrderServiceEmployeeWorkSessionDTO request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var employeeId = AuthenticatedUserClaims.GetEmployeeId(User);
            if (!employeeId.HasValue)
            {
                return Unauthorized(new { Message = "Authenticated employee is required." });
            }

            var canManageAnySession = AuthenticatedUserClaims.HasPermission(User, Permissions.WorkSessionsManage);
            var result = await _service.CreateOrUpdateWorkSession(
                request.RepairOrderServiceEmployeeId,
                employeeId.Value,
                request.WorkStatus,
                canManageAnySession);

            return result switch
            {
                RepairOrderServiceEmployeeWorkSessionsResponse.Success =>
                    Ok(new { Message = "Work session toggled." }),
            RepairOrderServiceEmployeeWorkSessionsResponse.RepairOrderServiceEmployeeNotFound =>
                    NotFound(new { Message = "Repair order service employee not found." }),
                RepairOrderServiceEmployeeWorkSessionsResponse.Failed =>
                    StatusCode(500, new { Message = "Failed to toggle work session." }),
                RepairOrderServiceEmployeeWorkSessionsResponse.CantStartNewWorkSessionWhileAnotherIsInProgress =>
                    BadRequest(new { Message = "Cannot start a new work session while another is in progress." }),
                _ => StatusCode(500, new { Message = "Failed to toggle work session." })
            };
        }

    }
}
