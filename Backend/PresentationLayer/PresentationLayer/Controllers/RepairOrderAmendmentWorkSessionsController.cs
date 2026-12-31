using BusinessLayer.Authorization;
using BusinessLayer.DTOs.RepairOrderAmendments;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Shared.Enums;
using PresentationLayer.Helpers;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/repair-order-amendment-work-sessions")]
public sealed class RepairOrderAmendmentWorkSessionsController : ControllerBase
{
    private readonly RepairOrderAmendmentWorkSessionsService _service;

    public RepairOrderAmendmentWorkSessionsController(RepairOrderAmendmentWorkSessionsService service)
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
    public async Task<IActionResult> Toggle([FromBody] RepairOrderAmendmentServiceEmployeeWorkSessionDTO request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var employeeId = AuthenticatedUserClaims.GetEmployeeId(User);
        if (!employeeId.HasValue)
            return Unauthorized(new { Message = "Authenticated employee is required." });
        var canManageAnySession = AuthenticatedUserClaims.HasPermission(User, Permissions.WorkSessionsManage);
        var response = await _service.ToggleAsync(request, employeeId.Value, canManageAnySession);

        return response switch
        {
            RepairOrderAmendmentResponse.Success => Ok(new { Message = "Amendment work session toggled." }),
            RepairOrderAmendmentResponse.AssignmentNotFound => NotFound(new { Message = "Amendment service employee assignment not found." }),
            RepairOrderAmendmentResponse.AssignmentCompleted => BadRequest(new { Message = "The amendment service employee assignment is completed." }),
            RepairOrderAmendmentResponse.WorkSessionConflict => BadRequest(new { Message = "Cannot start a new work session while another is in progress." }),
            RepairOrderAmendmentResponse.InvalidStatus => BadRequest(new { Message = "Work status is not valid." }),
            _ => StatusCode(500, new { Message = "Failed to toggle amendment work session." })
        };
    }

    [HttpGet("assignment/{assignmentId:int}")]
    [SwaggerOperation(Summary = "Get endpoint", Description = "Executes the Get endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.WorkSessionsView)]
    public async Task<IActionResult> Get(int assignmentId)
    {
        var employeeId = User.IsInRole(nameof(RoleEnum.Mechanic))
            ? AuthenticatedUserClaims.GetEmployeeId(User)
            : null;
        var result = await _service.GetAsync(assignmentId, employeeId);
        if (result.Response == RepairOrderAmendmentResponse.Success)
            return Ok(result.Sessions);

        return result.Response switch
        {
            RepairOrderAmendmentResponse.AssignmentNotFound => NotFound(new { Message = "Amendment service employee assignment not found." }),
            _ => StatusCode(500, new { Message = "Failed to retrieve amendment work sessions." })
        };
    }
}
