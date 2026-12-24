using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Inspections;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;
using System.Security.Claims;

namespace PresentationLayer.Controllers;

[ApiController]
[Route("api/vehicle-inspections")]
[Authorize]
public class VehicleInspectionsController : ControllerBase
{
    private readonly VehicleInspectionService _service;

    public VehicleInspectionsController(VehicleInspectionService service)
    {
        _service = service;
    }

    [HttpGet("stats")]
    [SwaggerOperation(Summary = "GetStats endpoint", Description = "Executes the GetStats endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InspectionsView)]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _service.GetStatsAsync();
        return Ok(stats);
    }


    [HttpPost()]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InspectionsManage)]
    public async Task<IActionResult> Create([FromBody] CreateVehicleInspectionRequest request)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { Message = "Invalid user" });

        int? employeeId = null;
        var employeeIdClaim = User.FindFirstValue("employee_id");
        if (int.TryParse(employeeIdClaim, out var parsedEmployeeId) && parsedEmployeeId > 0)
            employeeId = parsedEmployeeId;

        var (success, response) = await _service.CreateVehicleInspectionAsync(request, userId, employeeId);
        if (!success)
        {
            return response switch
            {
                Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.vehicleCheckInNotFound
                    => NotFound(new { Message = "Vehicle check-in was not found." }),
                Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.vehicleCheckInNotCompleted
                    => BadRequest(new { Message = "Vehicle check-in must be completed before creating an inspection." }),
                Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.mechanicNotFound
                    => NotFound(new { Message = "Mechanic was not found." }),
                Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.inspectionItemNotFound
                    => NotFound(new { Message = "One or more inspection items were not found." }),
                Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.partNotFound
                    => NotFound(new { Message = "One or more parts were not found." }),
                Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.partQuantityNotAvailable
                    => BadRequest(new { Message = "One or more parts do not have enough quantity in stock." }),
                Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.inspectionServicesNotFound
                    => NotFound(new { Message = "One or more inspection services were not found." }),
                Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.vehicleCheckInAlreadyHasInspection
                    => Conflict(new { Message = "This vehicle check-in is already linked to an inspection." }),
                _ => BadRequest(new { Message = "The vehicle inspection request is invalid." })
            };
        }

        return Ok(new { Message = "Vehicle inspection created successfully." });
    }

    [HttpGet]
    [SwaggerOperation(Summary = "GetAll endpoint", Description = "Executes the GetAll endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InspectionsView)]
    public async Task<IActionResult> GetAll([FromQuery] InspectionQueryDTO query)
    {
        if (query == null) query = new InspectionQueryDTO();
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (query.Page <= 0)
            return BadRequest(new { Message = "Page must be greater than 0" });
        if (query.PageSize <= 0 || query.PageSize > 100)
            return BadRequest(new { Message = "PageSize must be between 1 and 100" });

        var (items, total) = await _service.GetInspectionsAsync(query);

        return Ok(new PagedResponseDTO<InspectionReadDTO>
        {
            Data = items,
            TotalCount = total,
            Page = query.Page,
            PageSize = query.PageSize
        });
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InspectionsExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        const int pageSize = 100;

        var (firstPage, total) = await _service.GetInspectionsAsync(new InspectionQueryDTO
        {
            Page = 1,
            PageSize = pageSize
        });

        var allInspections = firstPage.ToList();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);

        for (var page = 2; page <= totalPages; page++)
        {
            var (items, _) = await _service.GetInspectionsAsync(new InspectionQueryDTO
            {
                Page = page,
                PageSize = pageSize
            });
            allInspections.AddRange(items);
        }

        var bytes = CsvExportHelper.Build(
            new[]
            {
                "Id", "Vehicle", "LicensePlate", "Customer", "CustomerPhone", "InspectionDate",
                "Mileage", "Status", "AssignedEmployee", "GeneralDiagnosis", "Notes",
                "UpdatedAt", "VehicleCheckInId", "MechanicId"
            },
            allInspections,
            inspection => new[]
            {
                inspection.Id.ToString(),
                inspection.Vehicle ?? string.Empty,
                inspection.LicensePlate ?? string.Empty,
                inspection.Customer ?? string.Empty,
                inspection.CustomerPhone ?? string.Empty,
                CsvExportHelper.FormatDate(inspection.InspectionDate),
                inspection.Mileage?.ToString() ?? string.Empty,
                inspection.Status.ToString(),
                inspection.AssignedEmployee ?? string.Empty,
                inspection.GeneralDiagnosis ?? string.Empty,
                inspection.Notes ?? string.Empty,
                CsvExportHelper.FormatDate(inspection.UpdatedAt),
                inspection.VehicleCheckInId.ToString(),
                inspection.MechanicId.ToString()
            });

        return File(bytes, "text/csv", "vehicle-inspections.csv");
    }

    //[HttpGet("count")]
    //public async Task<IActionResult> Count([FromQuery] InspectionCountQueryDTO query)
    //{
    //    if (query == null) query = new InspectionCountQueryDTO();
    //    if (!ModelState.IsValid) return BadRequest(ModelState);

    //    var total = await _service.CountInspectionsAsync(query);
    //    return Ok(new { TotalCount = total });
    //}

    [HttpGet("search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InspectionsView)]
    public async Task<IActionResult> Search([FromQuery] InspectionSearchDTO query)
    {
        if (query == null) query = new InspectionSearchDTO();
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (string.IsNullOrWhiteSpace(query.SearchTerm))
            return BadRequest(new { Message = "SearchTerm is required" });

        if (query.Page <= 0)
            return BadRequest(new { Message = "Page must be greater than 0" });
        if (query.PageSize <= 0 || query.PageSize > 100)
            return BadRequest(new { Message = "PageSize must be between 1 and 100" });

        var (items, total) = await _service.SearchInspectionsAsync(query);

        return Ok(new PagedResponseDTO<InspectionReadDTO>
        {
            Data = items,
            TotalCount = total,
            Page = query.Page,
            PageSize = query.PageSize
        });
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InspectionsView)]
    public async Task<IActionResult> GetById(int id)
    {
        var inspection = await _service.GetByIdAsync(id);
        if (inspection == null)
            return NotFound(new { Message = Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.vehicleInspectionNotFound });

        return Ok(inspection);
    }

    [HttpPut("{id:int}")]
    [SwaggerOperation(Summary = "Update endpoint", Description = "Executes the Update endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InspectionsManage)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateVehicleInspectionRequest request)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var response = await _service.UpdateVehicleInspectionAsync(id, request);
        return response switch
        {
            Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.vehicleInspectionNotFound
                => NotFound(new { Message = "Vehicle inspection was not found." }),
            Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.mechanicNotFound
                => NotFound(new { Message = "Mechanic was not found." }),
            Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.inspectionItemNotFound
                => NotFound(new { Message = "One or more inspection items were not found." }),
            Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.partNotFound
                => NotFound(new { Message = "One or more parts were not found." }),
            Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.inspectionServicesNotFound
                => NotFound(new { Message = "One or more inspection services were not found." }),
            Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.vehicleInspectionUpdated
                => Ok(new { Message = "Vehicle inspection updated successfully." }),
            _ => BadRequest(new { Message = "The vehicle inspection update request is invalid." })
        };
    }

    [HttpPatch("{id:int}/complete")]
    [SwaggerOperation(Summary = "Complete endpoint", Description = "Executes the Complete endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InspectionsStatus)]
    public async Task<IActionResult> Complete(int id)
    {
        var response = await _service.CompleteVehicleInspectionAsync(id);
        return response == Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.vehicleInspectionNotFound
            ? NotFound(new { Message = response })
            : response == Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.success
                ? Ok(new { Message = response })
                : Conflict(new { Message = response });
    }

    [HttpPatch("{id:int}/cancel")]
    [SwaggerOperation(Summary = "Cancel endpoint", Description = "Executes the Cancel endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InspectionsStatus)]
    public async Task<IActionResult> Cancel(int id)
    {
        var response = await _service.CancelVehicleInspectionAsync(id);
        return response == Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.vehicleInspectionNotFound
            ? NotFound(new { Message = response })
            : response == Shared.Enums.VehicleInspectionReponse.enVehicleInspectionResponse.success
                ? Ok(new { Message = response })
                : Conflict(new { Message = response });
    }
}
