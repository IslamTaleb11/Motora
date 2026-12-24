using BusinessLayer.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/customers/{customerId:int}/vehicles")]
public class CustomerVehiclesController : ControllerBase
{
    private readonly BusinessLayer.Services.CustomerService _service;
    private readonly BusinessLayer.Services.VehicleService _vehicleService;

    public CustomerVehiclesController(BusinessLayer.Services.CustomerService service, BusinessLayer.Services.VehicleService vehicleService)
    {
        _service = service;
        _vehicleService = vehicleService;
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerVehiclesManage)]
    public async Task<IActionResult> Create([FromBody] BusinessLayer.DTOs.Customers.CustomerVehicleCreateDTO dto)
    {
        var created = await _service.AddVehicleToCustomerAsync(dto.CustomerId, dto.VehicleId);
        if (!created) return BadRequest(new { message = "Unable to link vehicle to customer. Verify customer and vehicle exist and are not already linked." });

        return Ok(new { message = "Vehicle linked to customer successfully." });
    }

    [HttpPost("create-vehicle")]
    [SwaggerOperation(Summary = "CreateVehicleAndLink endpoint", Description = "Executes the CreateVehicleAndLink endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerVehiclesManage)]
    public async Task<IActionResult> CreateVehicleAndLink([FromBody] BusinessLayer.DTOs.Vehicles.VehicleCreateMultipleDTO dto)
    {
        // DTO validation by [ApiController]
        var id = await _vehicleService.CreateAndLinkToCustomersAsync(dto);
        if (id == -1) return BadRequest(new { message = "Plate number already exists." });
        if (id == -2) return BadRequest(new { message = "Customer not found." });
        if (id <= 0) return BadRequest(new { message = "Failed to create vehicle." });

        return Ok(new { Id = id });
    }

    [HttpGet]
    [SwaggerOperation(Summary = "GetByCustomer endpoint", Description = "Executes the GetByCustomer endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerVehiclesView)]
    public async Task<IActionResult> GetByCustomer(int customerId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100) return BadRequest("Invalid paging parameters.");

        var items = await _service.GetVehiclesByCustomerPagedAsync(customerId, page, pageSize);

        return Ok(new
        {
            Data = items
        });
    }
}
