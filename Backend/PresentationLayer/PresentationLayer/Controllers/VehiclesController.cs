using BusinessLayer.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
using BusinessLayer.Services;
using BusinessLayer.DTOs.Vehicles;
using System.Text;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly BusinessLayer.Services.VehicleService _service;
    private readonly BusinessLayer.Services.CustomerService _customerService;

    public VehiclesController(BusinessLayer.Services.VehicleService service, BusinessLayer.Services.CustomerService customerService)
    {
        _service = service;
        _customerService = customerService;
    }

    [HttpGet("search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> Search([FromQuery] BusinessLayer.DTOs.Vehicles.VehicleSearchQueryDTO query)
    {
        var page = query.Page <= 0 ? 1 : query.Page;
        var pageSize = query.PageSize <= 0 ? 10 : query.PageSize;

        var items = await _service.SearchAsync(query.SearchTerm, page, pageSize, query.Filter, query.Make, query.VehicleType, query.FuelType);
        return Ok(new { Data = items });
    }

    [HttpGet("active-count")]
    [SwaggerOperation(Summary = "GetActiveCount endpoint", Description = "Executes the GetActiveCount endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetActiveCount()
    {
        var count = await _service.CountActiveAsync();
        return Ok(new { ActiveCount = count });
    }

    [HttpGet("lookups")]
    [SwaggerOperation(Summary = "GetLookups endpoint", Description = "Executes the GetLookups endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetLookups()
    {
        var companies = await _service.GetCompaniesAsync();
        var models = await _service.GetModelsAsync();
        return Ok(new { Companies = companies, Models = models });
    }

    [HttpGet("types")]
    [SwaggerOperation(Summary = "GetTypes endpoint", Description = "Executes the GetTypes endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetTypes()
    {
        var types = await _service.GetVehicleTypesAsync();
        return Ok(types);
    }



    [HttpGet("fuel-types")]
    [SwaggerOperation(Summary = "GetFuelTypes endpoint", Description = "Executes the GetFuelTypes endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetFuelTypes()
    {
        var types = await _service.GetFuelTypesAsync();
        return Ok(types);
    }

    [HttpPut("{id}")]
    [SwaggerOperation(Summary = "Update endpoint", Description = "Executes the Update endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesManage)]
    public async Task<IActionResult> Update(int id, [FromBody] VehicleUpdateDTO dto)
    {
        if (id <= 0) return BadRequest(new { Message = "Invalid vehicle id" });

        var (success, response) = await _service.UpdateVehicleAsync(id, dto);

        if (!success && response == Shared.Enums.VehicleUpdateResponseEnum.enResponse.NotFound)
            return NotFound(new { Message = "Vehicle not found, fuel type not found or owner not found" });
        if (!success && response == Shared.Enums.VehicleUpdateResponseEnum.enResponse.Conflict)
        {
            return Conflict(new { Message = "The selected vehicle model does not belong to this company." });
        }

        if (!success && response == Shared.Enums.VehicleUpdateResponseEnum.enResponse.ExistingPlate)
            return BadRequest(new { Message = "Plate number already exists" });

        if (!success && response == Shared.Enums.VehicleUpdateResponseEnum.enResponse.DatabaseError)
            return StatusCode(500, new { Message = "An error occurred while updating the vehicle" });

        return Ok(new { Message = "Vehicle updated successfully" });
    }

    [HttpGet("paged")]
    [SwaggerOperation(Summary = "GetPaged endpoint", Description = "Executes the GetPaged endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetPaged([FromQuery] BusinessLayer.DTOs.Vehicles.VehiclePagedQueryDTO query)
    {

        var items = await _service.GetPagedAsync(query.Page, query.PageSize, query.Filter, query.Make, query.VehicleType, query.FuelType);

        return Ok(new { Data = items });
    }

    [HttpGet("table/counts")]
    [SwaggerOperation(Summary = "GetTableCounts endpoint", Description = "Executes the GetTableCounts endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetTableCounts([FromQuery] BusinessLayer.DTOs.Vehicles.VehicleCountQueryDTO query)
    {
        var counts = await _service.GetTableCountsAsync(query);
        return Ok(counts);
    }

    [HttpGet("{id}/owners")]
    [SwaggerOperation(Summary = "GetOwners endpoint", Description = "Executes the GetOwners endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetOwners(int id)
    {
        var exists = await _service.VehicleExistsAsync(id);
        if (!exists) return NotFound(new { Message = "Vehicle not found" });

        var owners = await _service.GetVehicleOwnersAsync(id);
        return Ok(owners);
    }



    [HttpPut("{id}/deactivate")]
    [SwaggerOperation(Summary = "Deactivate endpoint", Description = "Executes the Deactivate endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesManage)]
    public async Task<IActionResult> Deactivate(int id)
    {
        if (id <= 0) return BadRequest(new { Message = "Invalid vehicle id" });

        var success = await _service.SetActiveAsync(id, false);
        if (!success) return NotFound(new { Message = "Vehicle not found" });

        return Ok(new { Message = "Vehicle deactivated" });
    }

    [HttpPut("{id}/activate")]
    [SwaggerOperation(Summary = "Activate endpoint", Description = "Executes the Activate endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesManage)]
    public async Task<IActionResult> Activate(int id)
    {
        if (id <= 0) return BadRequest(new { Message = "Invalid vehicle id" });

        var success = await _service.SetActiveAsync(id, true);
        if (!success) return NotFound(new { Message = "Vehicle not found" });

        return Ok(new { Message = "Vehicle activated" });
    }

    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "GetDetails endpoint", Description = "Executes the GetDetails endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetDetails(int id)
    {
        var vehicle = await _service.GetVehicleDetailsAsync(id);
        if (vehicle == null) return NotFound(new { Message = "Vehicle not found" });
        return Ok(vehicle);
    }

    [HttpGet("{id}/statistics")]
    [SwaggerOperation(Summary = "GetStatistics endpoint", Description = "Executes the GetStatistics endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetStatistics(int id)
    {
        var stats = await _service.GetVehicleStatisticsAsync(id);
        if (stats == null) return NotFound(new { Message = "Vehicle not found" });
        return Ok(stats);
    }

    [HttpGet("{id}/repair/history")]
    [SwaggerOperation(Summary = "GetRepairHistory endpoint", Description = "Executes the GetRepairHistory endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetRepairHistory(int id, [FromQuery] BusinessLayer.DTOs.Vehicles.ServiceHistoryFilterDTO filter)
    {
        var items = await _service.GetRepairHistoryAsync(id, filter);
        return Ok(new { Data = items });
    }

    [HttpGet("{id}/repair/history/count")]
    [SwaggerOperation(Summary = "GetRepairHistoryCount endpoint", Description = "Executes the GetRepairHistoryCount endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetRepairHistoryCount(int id, [FromQuery] int? serviceId)
    {
        var count = await _service.GetRepairHistoryCountAsync(id, serviceId);
        return Ok(new { Count = count });
    }

    [HttpGet("{id}/associated-customers")]
    [SwaggerOperation(Summary = "GetAssociatedCustomers endpoint", Description = "Executes the GetAssociatedCustomers endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetAssociatedCustomers(int id)
    {
        var exists = await _service.VehicleExistsAsync(id);
        if (!exists) return NotFound(new { Message = "Vehicle not found" });

        var customers = await _service.GetAssociatedCustomersAsync(id);
        return Ok(customers);
    }

    [HttpPost("link-customer")]
    [SwaggerOperation(Summary = "LinkCustomer endpoint", Description = "Executes the LinkCustomer endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesManage)]
    public async Task<IActionResult> LinkCustomer([FromBody] BusinessLayer.DTOs.Vehicles.LinkCustomerDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (dto.CustomerIds == null || dto.CustomerIds.Count == 0)
            return BadRequest(new { Message = "No customer ids provided" });

        // Validate ids
        if (dto.CustomerIds.Any(id => id <= 0))
            return BadRequest(new { Message = "All customer ids must be greater than 0" });

        var (success, error) = await _customerService.AddVehiclesToCustomersAsync(dto.CustomerIds, dto.VehicleId);

        if (!success)
        {
            if (!string.IsNullOrEmpty(error) && error.Contains("not found", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { Message = error });

            if (!string.IsNullOrEmpty(error) && error.Contains("already linked", StringComparison.OrdinalIgnoreCase))
                return Conflict(new { Message = error });

            return BadRequest(new { Message = error ?? "Unable to link customers to vehicle" });
        }

        return Ok(new { Message = "Vehicle linked to customers successfully" });
    }

    [HttpGet("{id}/check-ins")]
    [SwaggerOperation(Summary = "GetCheckInHistory endpoint", Description = "Executes the GetCheckInHistory endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetCheckInHistory(int id, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var exists = await _service.VehicleExistsAsync(id);
        if (!exists) return NotFound(new { Message = "Vehicle not found" });

        var items = await _service.GetCheckInHistoryAsync(id, page, pageSize);
        return Ok(new { Data = items });
    }

    [HttpGet("{id}/check-ins/count")]
    [SwaggerOperation(Summary = "GetCheckInHistoryCount endpoint", Description = "Executes the GetCheckInHistoryCount endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetCheckInHistoryCount(int id)
    {
        var exists = await _service.VehicleExistsAsync(id);
        if (!exists) return NotFound(new { Message = "Vehicle not found" });

        var count = await _service.GetCheckInHistoryCountAsync(id);
        return Ok(new { Count = count });
    }

    [HttpGet("{id}/activity-feed")]
    [SwaggerOperation(Summary = "GetActivityFeed endpoint", Description = "Returns the vehicle's latest five check-ins, inspections and repair orders.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetActivityFeed(int id, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var exists = await _service.VehicleExistsAsync(id);
        if (!exists) return NotFound(new { Message = "Vehicle not found" });

        var result = await _service.GetActivityFeedAsync(id, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}/activities")]
    [SwaggerOperation(Summary = "GetActivities endpoint", Description = "Executes the GetActivities endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetActivities(int id)
    {
        var exists = await _service.VehicleExistsAsync(id);
        if (!exists) return NotFound(new { Message = "Vehicle not found" });
        var activities = await _service.GetActivitiesAsync(id);
        return Ok(activities);
    }



    [HttpGet("count")]
    [SwaggerOperation(Summary = "GetCounts endpoint", Description = "Executes the GetCounts endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesView)]
    public async Task<IActionResult> GetCounts()
    {
        var counts = await _service.GetCountsAsync();
        return Ok(counts);
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehiclesExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        // small/medium datasets only - build CSV in memory
        var vehicles = await _service.GetPagedAsync(1, int.MaxValue, VehicleFilterEnum.enVehicleFilter.All, string.Empty, string.Empty, string.Empty);

        static string Escape(string? s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return '"' + s.Replace("\"", "\"\"") + '"';
        }

        var sb = new StringBuilder();
        sb.AppendLine("Id,PlateNumber,Year,Mileage,CompanyName,ModelName,FuelTypes,VehicleType,IsActive,CreatedAt,Owners,LastVisit");

        foreach (var v in vehicles)
        {
            var fuelTypes = v.FuelTypeNames != null ? string.Join("|", v.FuelTypeNames) : string.Empty;

            sb.AppendLine(string.Join(",",
                v.Id.ToString(),
                Escape(v.PlateNumber),
                v.Year.ToString(),
                v.Mileage.ToString(),
                Escape(v.CompanyName),
                Escape(v.ModelName),
                Escape(fuelTypes),
                Escape(v.VehicleType),
                v.IsActive ? "true" : "false",
                Escape(v.CreatedAt.ToString("o")),
                Escape(v.Owners != null ? string.Join("|", v.Owners) : string.Empty),
                Escape(v.LastVisit?.ToString("o"))
            ));
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", "vehicles.csv");
    }
}
