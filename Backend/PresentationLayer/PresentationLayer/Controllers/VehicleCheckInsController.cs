using BusinessLayer.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Text;
using BusinessLayer.Services;
using BusinessLayer.DTOs.CheckIns;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Route("api/vehicle-check-ins")]
[Authorize]
public class VehicleCheckInsController : ControllerBase
{
    private readonly VehicleCheckInService _service;

    public VehicleCheckInsController(VehicleCheckInService service)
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
    [Authorize(Policy = Permissions.VehicleCheckInsView)]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _service.GetStatsAsync();
        return Ok(stats);
    }

    [HttpGet("appointments/used")]
    [SwaggerOperation(Summary = "GetUsedAppointmentIds endpoint", Description = "Executes the GetUsedAppointmentIds endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehicleCheckInsView)]
    public async Task<IActionResult> GetUsedAppointmentIds()
    {
        var ids = await _service.GetUsedAppointmentIdsAsync();
        return Ok(ids);
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportCsv endpoint", Description = "Executes the ExportCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehicleCheckInsExport)]
    public async Task<IActionResult> ExportCsv(
        [FromQuery] CheckInStatusEnum.enStatus? status,
        [FromQuery] int? intakeType,
        [FromQuery] int? advisorId,
        [FromQuery] DateTime? date,
        [FromQuery] string? searchTerm)
    {
        var query = new CheckInQueryDTO
        {
            Status = status,
            IntakeType = intakeType,
            AdvisorId = advisorId,
            Date = date
        };

        var items = await _service.GetAllForExportAsync(query, searchTerm);

        static string Escape(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static string FuelLabel(int level) => level switch
        {
            0 => "Empty",
            1 => "1/4",
            2 => "1/2",
            3 => "3/4",
            4 => "Full",
            _ => level.ToString()
        };

        static string StatusLabel(CheckInStatusEnum.enStatus value) => value switch
        {
            CheckInStatusEnum.enStatus.InProgress => "In Progress",
            CheckInStatusEnum.enStatus.Cancelled => "Cancelled",
            CheckInStatusEnum.enStatus.Completed => "Completed",
            _ => "Awaiting"
        };

        var sb = new StringBuilder();
        sb.AppendLine("Id,Vehicle,LicensePlate,Customer,CustomerPhone,Mileage,FuelLevel,IntakeType,Received,CompletedAt,Advisor,Status,Notes");

        foreach (var item in items)
        {
            sb.AppendLine(string.Join(",",
                item.Id.ToString(),
                Escape(item.VehicleName),
                Escape(item.LicensePlate),
                Escape(item.CustomerName),
                Escape(item.CustomerPhone),
                item.Mileage?.ToString() ?? "",
                FuelLabel(item.FuelLevel),
                Escape(item.IntakeType),
                Escape(item.Received.ToString("yyyy-MM-dd HH:mm")),
                item.CompletedAt?.ToString("yyyy-MM-dd HH:mm") ?? "",
                Escape(item.Advisor),
                Escape(StatusLabel(item.Status)),
                Escape(item.Notes)
            ));
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", $"vehicle_check_ins_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv");
    }

    [HttpGet]
    [SwaggerOperation(Summary = "GetAll endpoint", Description = "Executes the GetAll endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehicleCheckInsView)]
    public async Task<IActionResult> GetAll([FromQuery] CheckInQueryDTO query)
    {
        if (query == null) query = new CheckInQueryDTO();
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (query.Page <= 0) return BadRequest(new { Message = "Page must be greater than 0" });
        if (query.PageSize <= 0 || query.PageSize > 200) return BadRequest(new { Message = "PageSize must be between 1 and 200" });

        var (items, total) = await _service.GetCheckInsAsync(query);
        return Ok(new { Data = items, TotalCount = total });
    }

    [HttpGet("search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehicleCheckInsView)]
    public async Task<IActionResult> Search([FromQuery] CheckInSearchDTO query)
    {
        if (query == null) query = new CheckInSearchDTO();
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (string.IsNullOrWhiteSpace(query.SearchTerm))
            return BadRequest(new { Message = "SearchTerm is required" });

        if (query.Page <= 0) return BadRequest(new { Message = "Page must be greater than 0" });
        if (query.PageSize <= 0 || query.PageSize > 200) return BadRequest(new { Message = "PageSize must be between 1 and 200" });

        var (items, total) = await _service.SearchCheckInsAsync(query);
        return Ok(new { Data = items, TotalCount = total });
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehicleCheckInsView)]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0) return BadRequest(new { Message = "Invalid check-in id" });

        var item = await _service.GetCheckInAsync(id);
        return item is null
            ? NotFound(new { Message = "Check-in not found" })
            : Ok(item);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehicleCheckInsCreate)]
    public async Task<IActionResult> Create([FromBody] CheckInCreateDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            return Unauthorized(new { Message = "Invalid user" });

        var (success, error, checkInId) = await _service.CreateCheckInAsync(dto, userId);

        if (!success)
        {
            return error switch
            {
                "Vehicle not found" => NotFound(new { Message = error }),
                "Customer not found" => NotFound(new { Message = error }),
                "Customer and vehicle are not linked" => BadRequest(new { Message = error }),
                "Appointment not found" => NotFound(new { Message = error }),
                "Appointment does not match customer/vehicle" => BadRequest(new { Message = error }),
                "Invalid fuel level" => BadRequest(new { Message = error }),
                "Complaint IDs required for walk-in check-in" => BadRequest(new { Message = error }),
                "One or more complaints not found" => NotFound(new { Message = error }),
                "A check-in already exists for this appointment" => Conflict(new { Message = error }),
                _ => StatusCode(500, new { Message = error ?? "Failed to create check-in" })
            };
        }

        return Ok(new { Message = "Check-in created", CheckInId = checkInId });
    }

    [HttpPut("{id:int}")]
    [SwaggerOperation(Summary = "Update endpoint", Description = "Executes the Update endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehicleCheckInsEdit)]
    public async Task<IActionResult> Update(int id, [FromBody] CheckInUpdateDTO dto)
    {
        if (id <= 0) return BadRequest(new { Message = "Invalid check-in id" });
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (success, error) = await _service.UpdateCheckInAsync(id, dto);

        if (!success)
        {
            return error switch
            {
                "Check-in not found" => NotFound(new { Message = error }),
                "Customer not found" => NotFound(new { Message = error }),
                "Vehicle not found" => NotFound(new { Message = error }),
                "Customer and vehicle are not linked" => BadRequest(new { Message = error }),
                "Appointment not found" => NotFound(new { Message = error }),
                "Appointment does not match customer/vehicle" => BadRequest(new { Message = error }),
                "Invalid fuel level" => BadRequest(new { Message = error }),
                "Complaint IDs required for walk-in check-in" => BadRequest(new { Message = error }),
                "One or more complaints not found" => NotFound(new { Message = error }),
                "A check-in already exists for this appointment" => Conflict(new { Message = error }),
                _ => StatusCode(500, new { Message = error ?? "Failed to update check-in" })
            };
        }

        return Ok(new { Message = "Check-in updated" });
    }

    [HttpPost("{id:int}/damage-images")]
    [Consumes("multipart/form-data")]
    [SwaggerOperation(Summary = "UploadDamageImage endpoint", Description = "Executes the UploadDamageImage endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [RequestSizeLimit(12 * 1024 * 1024)]
    [Authorize(Policy = Permissions.VehicleCheckInsEdit)]
    public async Task<IActionResult> UploadDamageImage(int id, [FromForm] UploadDamageImageForm form)
    {
        if (id <= 0) return BadRequest(new { Message = "Invalid check-in id" });
        var file = form.File;
        var description = form.Description;
        if (file == null || file.Length == 0) return BadRequest(new { Message = "No image provided" });

        await using var stream = file.OpenReadStream();

        var (success, error, image) = await _service.AddDamageImageAsync(
            id, stream, file.FileName, file.ContentType, file.Length, description);

        if (!success)
        {
            return error switch
            {
                "Check-in not found" => NotFound(new { Message = error }),
                "Image storage is not configured" => StatusCode(503, new { Message = error }),
                "Failed to upload image" => StatusCode(502, new { Message = error }),
                "Failed to save image" => StatusCode(500, new { Message = error }),
                _ => BadRequest(new { Message = error ?? "Failed to upload image" })
            };
        }

        return Ok(new { Message = "Image uploaded", Image = image });
    }

    [HttpDelete("{id:int}/damage-images/{imageId:int}")]
    [SwaggerOperation(Summary = "DeleteDamageImage endpoint", Description = "Executes the DeleteDamageImage endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.VehicleCheckInsDelete)]
    public async Task<IActionResult> DeleteDamageImage(int id, int imageId)
    {
        if (id <= 0 || imageId <= 0) return BadRequest(new { Message = "Invalid ids" });

        var (success, error) = await _service.DeleteDamageImageAsync(id, imageId);

        if (!success) return NotFound(new { Message = error });

        return Ok(new { Message = "Image deleted" });
    }
}

public sealed class UploadDamageImageForm
{
    public IFormFile? File { get; set; }
    public string? Description { get; set; }
}
