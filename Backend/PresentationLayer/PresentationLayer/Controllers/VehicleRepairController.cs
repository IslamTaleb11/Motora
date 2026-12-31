using BusinessLayer.Authorization;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/vehicle-repairs")]
public sealed class VehicleRepairController : ControllerBase
{
    private readonly VehicleRepairService _service;

    public VehicleRepairController(VehicleRepairService service)
    {
        _service = service;
    }

    [HttpPost("{id}/complete")]
    [SwaggerOperation(Summary = "CompleteVehicleRepair endpoint", Description = "Executes the CompleteVehicleRepair endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehicleRepairsComplete)]
    public async Task<IActionResult> CompleteVehicleRepair(int id)
    {
        var response = await _service.CompleteVehicleRepairAsync(id);
         
        return response switch
        {
            VehicleRepairResponse.Success => Ok(),
            VehicleRepairResponse.RepairOrderNotFound =>
                NotFound(new { Message = "Repair order not found." }),
            VehicleRepairResponse.VehicleRepairNotFound or
            VehicleRepairResponse.VehicleRepairNotFoundOrInProgress =>
                NotFound(new { Message = "Vehicle repair not found or is not in progress." }),
            VehicleRepairResponse.RepairOrderCancelled =>
                BadRequest(new { Message = "A cancelled repair order cannot be completed." }),
            VehicleRepairResponse.ActiveWorkSessionsExist =>
                BadRequest(new { Message = "Active work sessions still exist." }),
            VehicleRepairResponse.PendingAdditionalHoursExist =>
                BadRequest(new { Message = "Additional-hours requests are awaiting manager review." }),
            VehicleRepairResponse.ActiveStockReservationsExist =>
                BadRequest(new { Message = "Active stock reservations still exist." }),
            _ => StatusCode(500, new { Message = "Failed to complete vehicle repair." })
        };
    }


    [HttpPost("{repairOrderId}/finalize-compensation")]
    [SwaggerOperation(Summary = "FinalizeEmployeeCompensation endpoint", Description = "Executes the FinalizeEmployeeCompensation endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehicleRepairsComplete)]
    public async Task<IActionResult> FinalizeEmployeeCompensation(int repairOrderId)
    {
        var compensationResponse = await _service.FinalizeEmployeeCompensation(repairOrderId);

        return compensationResponse switch
        {
            VehicleRepairResponse.Success => Ok(),
            VehicleRepairResponse.VehicleRepairNotFound =>
                NotFound(new { Message = "Vehicle repair not found." }),
            VehicleRepairResponse.VehicleRepairNotFoundOrInProgress =>
                BadRequest(new { Message = "Complete the vehicle repair before finalizing employee compensation." }),
            _ => StatusCode(500, new { Message = "Failed to finalize employee compensation." })
        };
    }
}
