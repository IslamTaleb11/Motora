using BusinessLayer.Authorization;
using BusinessLayer.DTOs.RepairOrders;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/repair-orders")]
public sealed class RepairOrdersController : ControllerBase
{
    private readonly RepairOrderService _service;

    public RepairOrdersController(RepairOrderService service)
    {
        _service = service;
    }

    [HttpGet]
    [SwaggerOperation(Summary = "GetPaged endpoint", Description = "Executes the GetPaged endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrdersView)]
    public async Task<IActionResult> GetPaged([FromQuery] RepairOrderQueryDTO query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        return Ok(await _service.GetPagedAsync(query, AuthenticatedUserClaims.GetEmployeeId(User),
            AuthenticatedUserClaims.GetUserId(User)));
    }

    [HttpGet("customer/{customerId:int}")]
    [SwaggerOperation(
        Summary = "Get customer repair orders",
        Description = "Returns a paginated list of repair orders for a customer, filtered by the required search term.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [Authorize(Policy = Permissions.RepairOrdersView)]
    public async Task<IActionResult> GetByCustomer(
        int customerId,
        [FromQuery] RepairOrderSearchQueryDTO query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (customerId <= 0)
            return BadRequest(new { Message = "Customer ID must be greater than zero." });

        query.CustomerId = customerId;
        return Ok(await _service.SearchAsync(query, AuthenticatedUserClaims.GetEmployeeId(User),
            AuthenticatedUserClaims.GetUserId(User)));
    }

    [HttpGet("search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrdersView)]
    public async Task<IActionResult> Search([FromQuery] RepairOrderSearchQueryDTO query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (string.IsNullOrWhiteSpace(query.SearchTerm))
            return BadRequest(new { Message = "SearchTerm is required." });

        return Ok(await _service.SearchAsync(query, AuthenticatedUserClaims.GetEmployeeId(User),
            AuthenticatedUserClaims.GetUserId(User)));
    }

    [HttpGet("statistics")]
    [SwaggerOperation(Summary = "GetRepairOrdersStatistics endpoint", Description = "Executes the GetRepairOrdersStatistics endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrdersView)]
    public async Task<IActionResult> GetRepairOrdersStatistics()
    {
        return Ok(await _service.GetStatisticsAsync(AuthenticatedUserClaims.GetEmployeeId(User),
            AuthenticatedUserClaims.GetUserId(User)));
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrdersView)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var result = await _service.GetPagedAsync(new RepairOrderQueryDTO
        {
            PageNumber = 1,
            PageSize = int.MaxValue
        }, AuthenticatedUserClaims.GetEmployeeId(User), AuthenticatedUserClaims.GetUserId(User));

        var bytes = CsvExportHelper.Build(
            new[]
            {
                "Id", "OrderNumber", "Customer", "CustomerPhone", "PlateNumber",
                "Company", "Model", "Status", "IsCompleted", "TotalPrice", "CreatedAt"
            },
            result.Data,
            order => new[]
            {
                order.Id.ToString(),
                order.OrderNumber,
                order.CustomerName,
                order.CustomerPhone,
                order.VehiclePlateNumber,
                order.VehicleCompanyName,
                order.VehicleModelName,
                order.Status.ToString(),
                order.IsCompleted ? "true" : "false",
                order.TotalPrice.ToString(),
                CsvExportHelper.FormatDate(order.CreatedAt)
            });

        return File(bytes, "text/csv", "repair-orders.csv");
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrdersCreate)]
    public async Task<IActionResult> Create([FromBody] RepairOrderCreateDTO request)
    {
        var response = await _service.CreateAsync(request);

        return response switch
        {
            RepairOrderResponse.Success =>
                Ok(new { Message = "Repair order created successfully." }),
            RepairOrderResponse.VehicleInspectionNotFound =>
                NotFound(new { Message = "Vehicle inspection not found." }),
            RepairOrderResponse.VehicleInspectionNotCompleted =>
                BadRequest(new { Message = "Vehicle inspection must be completed before creating a repair order." }),
            RepairOrderResponse.RepairOrderAlreadyExists =>
                Conflict(new { Message = "A repair order already exists for this vehicle inspection." }),
            RepairOrderResponse.PartNotFound =>
                NotFound(new { Message = "One or more parts were not found or are inactive." }),
            RepairOrderResponse.PartQuantityNotAvailable =>
                BadRequest(new { Message = "One or more parts do not have enough quantity in stock." }),
            RepairOrderResponse.ServiceNotFound =>
                NotFound(new { Message = "One or more services were not found or are inactive." }),
            RepairOrderResponse.DuplicatePart =>
                BadRequest(new { Message = "A part cannot be included more than once." }),
            RepairOrderResponse.DuplicateService =>
                BadRequest(new { Message = "A service cannot be included more than once." }),
            RepairOrderResponse.EmptyItems =>
                BadRequest(new { Message = "At least one part or service is required." }),
            RepairOrderResponse.InvalidItem =>
                BadRequest(new { Message = "Quantity must be greater than zero and unit price must not be negative." }),
            _ => StatusCode(500, new { Message = "Failed to create repair order." })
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
    [Authorize(Policy = Permissions.RepairOrdersUpdate)]
    public async Task<IActionResult> Update(int id, [FromBody] RepairOrderUpdateDTO request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _service.UpdateAsync(id, request);

        return response switch
        {
            RepairOrderResponse.Success =>
                Ok(new { Message = "Repair order updated successfully." }),
            RepairOrderResponse.RepairOrderNotFound =>
                NotFound(new { Message = "Repair order not found." }),
            RepairOrderResponse.RepairOrderStatusNotEditable =>
                BadRequest(new { Message = "Repair order can only be updated while approval is pending." }),
            RepairOrderResponse.VehicleInspectionMismatch =>
                BadRequest(new { Message = "The vehicle inspection cannot be changed." }),
            RepairOrderResponse.VehicleInspectionNotFound =>
                NotFound(new { Message = "Vehicle inspection not found." }),
            RepairOrderResponse.VehicleInspectionNotCompleted =>
                BadRequest(new { Message = "Vehicle inspection must be completed before updating a repair order." }),
            RepairOrderResponse.PartNotFound =>
                NotFound(new { Message = "One or more parts were not found or are inactive." }),
            RepairOrderResponse.PartQuantityNotAvailable =>
                BadRequest(new { Message = "One or more parts do not have enough quantity in stock." }),
            RepairOrderResponse.ServiceNotFound =>
                NotFound(new { Message = "One or more services were not found or are inactive." }),
            _ => StatusCode(500, new { Message = "Failed to update repair order." })
        };
    }

    [HttpPatch("{id:int}/status")]
    [SwaggerOperation(Summary = "ChangeStatusAndAssignEmployees endpoint", Description = "Executes the ChangeStatusAndAssignEmployees endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrdersChangeStatusAndAssignEmployees)]
    public async Task<IActionResult> ChangeStatusAndAssignEmployees(
        int id,
        [FromBody] RepairOrderStatusAndEmployeesUpdateDTO request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _service.UpdateStatusAndServiceEmployeesAsync(id, request);

        return response switch
        {
            RepairOrderResponse.Success =>
                Ok(new { Message = "Repair order status and service employees updated successfully." }),
            RepairOrderResponse.RepairOrderNotFound =>
                NotFound(new { Message = "Repair order not found." }),
            RepairOrderResponse.RepairOrderStatusNotEditable =>
                BadRequest(new { Message = "Repair order status can only be changed while approval is pending." }),
            RepairOrderResponse.InvalidRepairOrderStatus =>
                BadRequest(new { Message = "Status is not valid." }),
            RepairOrderResponse.RepairOrderStatusUpdateConflict =>
                BadRequest(new { Message = "Repair order status changed before the update could be completed." }),
            RepairOrderResponse.RepairOrderServiceNotFound =>
                NotFound(new { Message = "One or more repair order services were not found." }),
            RepairOrderResponse.RepairOrderServiceDoesNotBelongToOrder =>
                BadRequest(new { Message = "One or more repair order services do not belong to the specified repair order." }),
            RepairOrderResponse.DuplicateRepairOrderService =>
                BadRequest(new { Message = "The same repair order service cannot be submitted more than once." }),
            RepairOrderResponse.EmployeeNotFound =>
                NotFound(new { Message = "One or more employees were not found." }),
            RepairOrderResponse.EmployeeInactive =>
                BadRequest(new { Message = "One or more employees are inactive." }),
            RepairOrderResponse.EmployeeCompensationNotConfigured =>
                BadRequest(new { Message = "One or more employees do not have a configured compensation plan." }),
            RepairOrderResponse.InvalidAllocatedHours =>
                BadRequest(new { Message = "Allocated hours must be greater than zero." }),
            RepairOrderResponse.AllocatedHoursExceedStandardLaborHours =>
                BadRequest(new { Message = "Total allocated hours for a service cannot exceed its standard labor hours." }),
            RepairOrderResponse.ServiceEmployeeAssignmentAlreadyExists =>
                Conflict(new { Message = "One or more employee assignments already exist for the specified repair order services." }),
            RepairOrderResponse.EmptyItems =>
                BadRequest(new { Message = "At least one service assignment with employees is required." }),
            _ => StatusCode(500, new { Message = "Failed to update repair order status and service employees." })
        };
    }



    [HttpGet("{repairOrderId}/services")]
    [SwaggerOperation(Summary = "GetRepairOrderServices endpoint", Description = "Executes the GetRepairOrderServices endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrdersView)]
    public async Task<IActionResult> GetRepairOrderServices(int repairOrderId)
    {
        if (repairOrderId <= 0)
        {
            return BadRequest();
        }

        var response = await _service.GetRepairOrderServicesAsync(repairOrderId);
        return response switch
        {
            null => NotFound(new { Message = "Repair order not found." }),
            _ => Ok(response)
        };
    }

    [HttpGet("{repairOrderServiceEmployeeId}/work-status")]
    [SwaggerOperation(Summary = "GetRepairOrderServicesEmployeeWorkStatus endpoint", Description = "Executes the GetRepairOrderServicesEmployeeWorkStatus endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.RepairOrdersView)]
    public async Task<IActionResult> GetRepairOrderServicesEmployeeWorkStatus(int repairOrderServiceEmployeeId)
    {
        if (repairOrderServiceEmployeeId <= 0)
        {
            return BadRequest();
        }

        var response = await _service.GetRepairOrderServiceEmployeeWorkStatusAsync(repairOrderServiceEmployeeId);
        return response switch
        {
            null => NotFound(new { Message = "Repair order service employee not found." }),
            _ => Ok(response)
        };
    }

}
