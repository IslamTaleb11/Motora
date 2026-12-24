using BusinessLayer.Authorization;
using BusinessLayer.DTOs.RepairOrderAmendments;
using BusinessLayer.DTOs.Common;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/repair-order-amendments")]
public sealed class RepairOrderAmendmentsController : ControllerBase
{
    private readonly RepairOrderAmendmentService _service;

    public RepairOrderAmendmentsController(RepairOrderAmendmentService service)
    {
        _service = service;
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrderAmendmentsView)]
    public async Task<IActionResult> GetById(int id)
    {
        var amendment = await _service.GetByIdAsync(id);
        return amendment is null
            ? NotFound(new { Message = "Repair order amendment not found." })
            : Ok(amendment);
    }

    [HttpGet("by-repair-order/{repairOrderId:int}")]
    [SwaggerOperation(Summary = "GetByRepairOrder endpoint", Description = "Executes the GetByRepairOrder endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrderAmendmentsView)]
    public async Task<IActionResult> GetByRepairOrder(int repairOrderId, [FromQuery] PagedRequestDTO query)
    {
        var amendments = await _service.GetByRepairOrderIdAsync(repairOrderId, query);
        return amendments is null
            ? NotFound(new { Message = "Repair order not found." })
            : Ok(amendments);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrderAmendmentsManage)]
    public async Task<IActionResult> Create([FromBody] RepairOrderAmendmentCreateDTO request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _service.CreateAsync(request);
        return response switch
        {
            RepairOrderAmendmentResponse.Success => Ok(new { Message = "Repair order amendment created successfully." }),
            RepairOrderAmendmentResponse.RepairOrderNotFound => NotFound(new { Message = "Repair order not found." }),
            RepairOrderAmendmentResponse.RepairOrderStatusNotEditable => BadRequest(new { Message = "An amendment can only be created for an accepted repair order." }),
            RepairOrderAmendmentResponse.AmendmentAlreadyExists => Conflict(new { Message = "An amendment already exists for this repair order." }),
            RepairOrderAmendmentResponse.PartNotFound => NotFound(new { Message = "One or more parts were not found or are inactive." }),
            RepairOrderAmendmentResponse.ServiceNotFound => NotFound(new { Message = "One or more services were not found or are inactive." }),
            RepairOrderAmendmentResponse.EmptyItems => BadRequest(new { Message = "At least one part or service is required." }),
            RepairOrderAmendmentResponse.PartNotInStock => BadRequest(new { Message = "One or more parts are not in stock." }),
            RepairOrderAmendmentResponse.VehicleRepairCompleted => BadRequest(new { Message = "Cannot create an amendment for a completed repair order." }),
            _ => StatusCode(500, new { Message = "Failed to create repair order amendment." })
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
    [Authorize(Policy = Permissions.RepairOrderAmendmentsManage)]
    public async Task<IActionResult> Update(int id, [FromBody] RepairOrderAmendmentUpdateDTO request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _service.UpdateAsync(id, request);
        return response switch
        {
            RepairOrderAmendmentResponse.Success => Ok(new { Message = "Repair order amendment updated successfully." }),
            RepairOrderAmendmentResponse.AmendmentNotFound => NotFound(new { Message = "Repair order amendment not found." }),
            RepairOrderAmendmentResponse.RepairOrderStatusNotEditable => BadRequest(new { Message = "An amendment can only be updated while approval is pending." }),
            RepairOrderAmendmentResponse.PartNotFound => NotFound(new { Message = "One or more parts were not found or are inactive." }),
            RepairOrderAmendmentResponse.ServiceNotFound => NotFound(new { Message = "One or more services were not found or are inactive." }),
            RepairOrderAmendmentResponse.EmptyItems => BadRequest(new { Message = "At least one part or service is required." }),
            RepairOrderAmendmentResponse.PartNotInStock => BadRequest(new { Message = "One or more parts are not in stock." }),
            _ => StatusCode(500, new { Message = "Failed to update repair order amendment." })
        };
    }

    [HttpPatch("{id:int}/status")]
    [SwaggerOperation(Summary = "ChangeStatus endpoint", Description = "Executes the ChangeStatus endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrderAmendmentsStatus)]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] RepairOrderAmendmentStatusUpdateDTO request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _service.ChangeStatusAsync(id, request);
        return response switch
        {
            RepairOrderAmendmentResponse.Success => Ok(new { Message = "Repair order amendment status updated successfully." }),
            RepairOrderAmendmentResponse.AmendmentNotFound => NotFound(new { Message = "Repair order amendment not found." }),
            RepairOrderAmendmentResponse.RepairOrderStatusNotEditable => BadRequest(new { Message = "Amendment status can only be changed while approval is pending." }),
            RepairOrderAmendmentResponse.InvalidStatus => BadRequest(new { Message = "Status is not valid." }),
            RepairOrderAmendmentResponse.StatusUpdateConflict => BadRequest(new { Message = "Amendment status changed before the update could be completed." }),
            _ => StatusCode(500, new { Message = "Failed to update amendment status." })
        };
    }

    [HttpPost("{id:int}/service-employees")]
    [SwaggerOperation(Summary = "CreateAssignments endpoint", Description = "Executes the CreateAssignments endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrderAmendmentsAssign)]
    public async Task<IActionResult> CreateAssignments(
        int id,
        [FromBody] List<RepairOrderAmendmentServiceEmployeeAssignmentDTO> request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _service.CreateAssignmentsAsync(id, request);
        return response switch
        {
            RepairOrderAmendmentResponse.Success => Ok(new { Message = "Amendment service employees assigned successfully." }),
            RepairOrderAmendmentResponse.AmendmentNotFound => NotFound(new { Message = "Repair order amendment not found." }),
            RepairOrderAmendmentResponse.RepairOrderStatusNotEditable => BadRequest(new { Message = "Employees can only be assigned to an accepted amendment." }),
            RepairOrderAmendmentResponse.ServiceNotFoundForAmendment => NotFound(new { Message = "One or more amendment services were not found." }),
            RepairOrderAmendmentResponse.EmployeeNotFound => NotFound(new { Message = "One or more employees were not found." }),
            RepairOrderAmendmentResponse.EmployeeInactive => BadRequest(new { Message = "One or more employees are inactive." }),
            RepairOrderAmendmentResponse.AssignmentAlreadyExists => Conflict(new { Message = "An employee is already assigned to one of these amendment services." }),
            RepairOrderAmendmentResponse.EmptyItems => BadRequest(new { Message = "At least one employee assignment is required." }),
            _ => StatusCode(500, new { Message = "Failed to assign amendment service employees." })
        };
    }

    [HttpGet("service-employees/{assignmentId:int}")]
    [SwaggerOperation(Summary = "GetAssignment endpoint", Description = "Executes the GetAssignment endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrderAmendmentsView)]
    public async Task<IActionResult> GetAssignment(int assignmentId)
    {
        var result = await _service.GetAssignmentAsync(assignmentId);
        return result.Response switch
        {
            RepairOrderAmendmentResponse.Success => Ok(result.Assignment),
            RepairOrderAmendmentResponse.AssignmentNotFound => NotFound(new { Message = "Amendment service employee assignment not found." }),
            _ => StatusCode(500, new { Message = "Failed to retrieve amendment service employee assignment." })
        };
    }
}
