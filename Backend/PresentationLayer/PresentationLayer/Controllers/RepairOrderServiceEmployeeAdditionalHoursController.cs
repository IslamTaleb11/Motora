using BusinessLayer.Authorization;
using BusinessLayer.DTOs.RepairOrderServiceEmployeeAdditionalHours;
using BusinessLayer.DTOs.RepairOrderServiceEmployeeWorkSessions;
using BusinessLayer.Services;
using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Shared.Enums;
using PresentationLayer.Helpers;

namespace PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RepairOrderServiceEmployeeAdditionalHoursController : ControllerBase
    {
        private readonly RepairOrderServiceEmployeeAdditionalHoursService _service;

        public RepairOrderServiceEmployeeAdditionalHoursController(RepairOrderServiceEmployeeAdditionalHoursService service)
        {
            _service = service;
        }

        [HttpPost()]
        [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Policy = Permissions.ExtraHoursCreate)]
        public async Task<IActionResult> Create([FromBody] CreateRepairOrderServiceEmployeeAdditionalHoursDTO request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var employeeId = AuthenticatedUserClaims.GetEmployeeId(User);
            if (!employeeId.HasValue)
            {
                return Unauthorized(new { Message = "Authenticated employee is required." });
            }

            var response = await _service.Create(request, employeeId.Value);

            return response switch
            {
                RepairOrderServiceEmployeeAdditionalHoursResponse.Success => Ok(),
                RepairOrderServiceEmployeeAdditionalHoursResponse.RepairOrderServiceEmployeeNotFound => NotFound("Repair order service employee not found."),
                RepairOrderServiceEmployeeAdditionalHoursResponse.AllocatedStandardLaborHoursExceeded => BadRequest("The allocated standard labor hours have not been exceeded."),
                RepairOrderServiceEmployeeAdditionalHoursResponse.RequestedAdditionalHoursExceedActualExcessHours => BadRequest("The requested additional hours exceed the actual excess hours."),
                RepairOrderServiceEmployeeAdditionalHoursResponse.FailedToCreate => StatusCode(StatusCodes.Status500InternalServerError, "Failed to create additional hours."),
                _ => StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
            };
        }


        [HttpPut("{requestId}/review")]
        [SwaggerOperation(Summary = "ReviewAdditionalHoursRequest endpoint", Description = "Executes the ReviewAdditionalHoursRequest endpoint.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Policy = Permissions.ExtraHoursReview)]
        public async Task<IActionResult> ReviewAdditionalHoursRequest([FromQuery] ReviewAdditionalHoursRequestDTO request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var employeeId = int.Parse(User.FindFirst("employee_id")!.Value);
            var response = await _service.ReviewAdditionalHoursRequestAsync(request, employeeId);

            return response switch
            {
                RepairOrderServiceEmployeeAdditionalHoursResponse.Success => Ok(),
                RepairOrderServiceEmployeeAdditionalHoursResponse.AdditionalHoursRequestNotFound => NotFound("Additional hours request not found."),
                RepairOrderServiceEmployeeAdditionalHoursResponse.ApprovedHoursRequiredForPartialApproval => BadRequest("Approved hours are required when partially approving an additional hours request."),
                RepairOrderServiceEmployeeAdditionalHoursResponse.ApprovedHoursMustBeLessThanRequestedHours => BadRequest("Approved hours must be less than the requested hours for a partial approval."),
                RepairOrderServiceEmployeeAdditionalHoursResponse.Failed => StatusCode(StatusCodes.Status500InternalServerError, "Failed to review additional hours request."),
                _ => StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
            };
        }


        [HttpGet]
        [Authorize(Policy = Permissions.ExtraHoursView)]
        public async Task<IActionResult> GetRequests([FromQuery] RepairOrderServiceEmployeeAdditionalHoursQueryDTO query)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            return Ok(await _service.GetRequestsAsync(query,
                GetOwnershipEmployeeId(), AuthenticatedUserClaims.GetUserId(User)));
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
            return Ok(await _service.GetStatisticsAsync(GetOwnershipEmployeeId(),
                AuthenticatedUserClaims.GetUserId(User)));
        }

        private int? GetOwnershipEmployeeId() =>
            User.IsInRole(nameof(RoleEnum.Mechanic))
                ? AuthenticatedUserClaims.GetEmployeeId(User)
                : null;

    }
}
