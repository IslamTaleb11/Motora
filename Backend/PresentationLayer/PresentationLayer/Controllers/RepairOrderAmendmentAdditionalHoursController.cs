using BusinessLayer.Authorization;
using BusinessLayer.DTOs.RepairOrderAmendments;
using BusinessLayer.DTOs.RepairOrderServiceEmployeeAdditionalHours;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Shared.Enums;
using PresentationLayer.Helpers;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/repair-order-amendment-additional-hours")]
public sealed class RepairOrderAmendmentAdditionalHoursController : ControllerBase
{
    private readonly RepairOrderAmendmentAdditionalHoursService _service;

    public RepairOrderAmendmentAdditionalHoursController(RepairOrderAmendmentAdditionalHoursService service)
    {
        _service = service;
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.ExtraHoursCreate)]
    public async Task<IActionResult> Create([FromBody] CreateRepairOrderAmendmentAdditionalHoursDTO request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var employeeId = AuthenticatedUserClaims.GetEmployeeId(User);
        if (!employeeId.HasValue)
            return Unauthorized(new { Message = "Authenticated employee is required." });
        var response = await _service.CreateAsync(request, employeeId.Value);

        return response switch
        {
            RepairOrderAmendmentResponse.Success => Ok(new { Message = "Amendment additional-hours request created successfully." }),
            RepairOrderAmendmentResponse.AssignmentNotFound => NotFound(new { Message = "Amendment service employee assignment not found." }),
            RepairOrderAmendmentResponse.InvalidAdditionalHoursStatus => BadRequest(new { Message = "Requested hours must be greater than zero." }),
            RepairOrderAmendmentResponse.AllocatedStandardLaborHoursExceeded => BadRequest(new { Message = "The allocated standard labor hours have not been exceeded." }),
            RepairOrderAmendmentResponse.RequestedAdditionalHoursExceedActualExcessHours => BadRequest(new { Message = "The requested additional hours exceed the actual excess hours." }),
            RepairOrderAmendmentResponse.FailedToCreate => StatusCode(500, new { Message = "Failed to create additional-hours request." }),
            _ => StatusCode(500, new { Message = "Failed to create additional-hours request." })
        };
    }

    [HttpPut("{requestId:int}/review")]
    [SwaggerOperation(Summary = "Review endpoint", Description = "Executes the Review endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.ExtraHoursReview)]
    public async Task<IActionResult> Review(int requestId, [FromBody] ReviewRepairOrderAmendmentAdditionalHoursDTO request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        request.RequestId = requestId;
        var employeeId = AuthenticatedUserClaims.GetEmployeeId(User);
        if (!employeeId.HasValue)
            return Unauthorized(new { Message = "Authenticated employee is required." });
        var response = await _service.ReviewAsync(request, employeeId.Value);

        return response switch
        {
            RepairOrderAmendmentResponse.Success => Ok(new { Message = "Amendment additional-hours request reviewed successfully." }),
            RepairOrderAmendmentResponse.AdditionalHoursRequestNotFound => NotFound(new { Message = "Additional-hours request not found." }),
            RepairOrderAmendmentResponse.ApprovedHoursRequired => BadRequest(new { Message = "Approved hours are required for approval." }),
            RepairOrderAmendmentResponse.ApprovedHoursInvalid => BadRequest(new { Message = "Approved hours must be between zero and requested hours." }),
            RepairOrderAmendmentResponse.InvalidAdditionalHoursStatus => BadRequest(new { Message = "The request status is not valid for review." }),
            _ => StatusCode(500, new { Message = "Failed to review additional-hours request." })
        };
    }

    [HttpGet]
    [SwaggerOperation(Summary = "GetRequests endpoint", Description = "Executes the GetRequests endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.ExtraHoursView)]
    public async Task<IActionResult> GetRequests([FromQuery] RepairOrderServiceEmployeeAdditionalHoursQueryDTO query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        return Ok(await _service.GetRequestsAsync(query,
            User.IsInRole(nameof(RoleEnum.Mechanic)) ? AuthenticatedUserClaims.GetEmployeeId(User) : null,
            AuthenticatedUserClaims.GetUserId(User)));
    }

    [HttpGet("Statistics")]
    [SwaggerOperation(Summary = "Statistics endpoint", Description = "Executes the Statistics endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.ExtraHoursView)]
    public async Task<IActionResult> Statistics()
    {
        return Ok(await _service.GetStatisticsAsync(User.IsInRole(nameof(RoleEnum.Mechanic)) ? AuthenticatedUserClaims.GetEmployeeId(User) : null,
            AuthenticatedUserClaims.GetUserId(User)));
    }

    [HttpGet("assignment/{assignmentId:int}")]
    [SwaggerOperation(Summary = "Get endpoint", Description = "Executes the Get endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.ExtraHoursView)]
    public async Task<IActionResult> Get(int assignmentId)
    {
        var employeeId = User.IsInRole(nameof(RoleEnum.Mechanic))
            ? AuthenticatedUserClaims.GetEmployeeId(User)
            : null;
        var result = await _service.GetAsync(assignmentId, employeeId);
        return result.Response switch
        {
            RepairOrderAmendmentResponse.Success => Ok(result.Items),
            RepairOrderAmendmentResponse.AssignmentNotFound => NotFound(new { Message = "Amendment service employee assignment not found." }),
            _ => StatusCode(500, new { Message = "Failed to retrieve additional-hours requests." })
        };
    }
}
