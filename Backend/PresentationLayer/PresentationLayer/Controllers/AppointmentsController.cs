using BusinessLayer.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
using BusinessLayer.Services;
using BusinessLayer.DTOs.Appointments;
using PresentationLayer.Helpers;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly AppointmentService _service;

    public AppointmentsController(AppointmentService service)
    {
        _service = service;
    }

    [HttpGet]
    [SwaggerOperation(Summary = "GetAll endpoint", Description = "Executes the GetAll endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.AppointmentsView)]
    public async Task<IActionResult> GetAll([FromQuery] BusinessLayer.DTOs.Appointments.AppointmentQueryDTO query)
    {
        if (query == null) query = new BusinessLayer.DTOs.Appointments.AppointmentQueryDTO();

        // enforce DTO validation
        if (!ModelState.IsValid) return BadRequest(ModelState);

        // validate DTO paging (consistent with other controllers)
        if (query.Page <= 0) return BadRequest(new { Message = "Page must be greater than 0" });
        if (query.PageSize <= 0 || query.PageSize > 200) return BadRequest(new { Message = "PageSize must be between 1 and 200" });

        var items = await _service.GetAppointmentsAsync(query);
        return Ok(items); // return only the data list as requested
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.AppointmentsExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var items = await _service.GetAppointmentsAsync(new AppointmentQueryDTO
        {
            Page = 1,
            PageSize = int.MaxValue
        });

        var bytes = CsvExportHelper.Build(
            new[]
            {
                "Id", "DateTime", "UpdatedAt", "IsActive", "Status",
                "CustomerId", "CustomerFirstName", "CustomerLastName", "CustomerPhoneNumber",
                "VehicleId", "VehiclePlateNumber", "VehicleYear", "VehicleMake", "VehicleModel",
                "Complaints"
            },
            items,
            appointment => new[]
            {
                appointment.Id.ToString(),
                CsvExportHelper.FormatDate(appointment.DateTime),
                CsvExportHelper.FormatDate(appointment.UpdatedAt),
                appointment.IsActive ? "true" : "false",
                appointment.Status.ToString(),
                appointment.CustomerId.ToString(),
                appointment.CustomerFirstName ?? string.Empty,
                appointment.CustomerLastName ?? string.Empty,
                appointment.CustomerPhoneNumber ?? string.Empty,
                appointment.VehicleId.ToString(),
                appointment.VehiclePlateNumber ?? string.Empty,
                appointment.VehicleYear?.ToString() ?? string.Empty,
                appointment.VehicleMake ?? string.Empty,
                appointment.VehicleModel ?? string.Empty,
                string.Join("|", appointment.ComplaintNames)
            });

        return File(bytes, "text/csv", "appointments.csv");
    }

    [HttpGet("count")]
    [SwaggerOperation(Summary = "Count endpoint", Description = "Executes the Count endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.AppointmentsView)]
    public async Task<IActionResult> Count([FromQuery] BusinessLayer.DTOs.Appointments.AppointmentCountDTO dto)
    {
        if (dto == null) dto = new BusinessLayer.DTOs.Appointments.AppointmentCountDTO();

        var result = await _service.CountBreakdownAsync(dto);
        return Ok(result);
    }

    [HttpGet("search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.AppointmentsView)]
    public async Task<IActionResult> Search([FromQuery] BusinessLayer.DTOs.Appointments.AppointmentSearchDTO dto)
    {
        if (dto == null) dto = new BusinessLayer.DTOs.Appointments.AppointmentSearchDTO();

        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (dto.Page <= 0) return BadRequest(new { Message = "Page must be greater than 0" });
        if (dto.PageSize <= 0 || dto.PageSize > 200) return BadRequest(new { Message = "PageSize must be between 1 and 200" });

        var (items, total, confirmed, cancelled, completed) = await _service.SearchAsync(dto);

        return Ok(new
        {
            Data = items,
            Total = total,
            Confirmed = confirmed,
            Cancelled = cancelled,
            Completed = completed
        });
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.AppointmentsManage)]
    public async Task<IActionResult> Create([FromBody] AppointmentCreateDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        // Retain single-DTO Create method; service will accept or wrap into a list as needed
        var (success, error, appointmentId) = await _service.CreateAppointmentAsync(dto);

        if (!success)
        {
            return error switch
            {
                "Vehicle not found" => NotFound(new { Message = error }),
                "Customer not found" => NotFound(new { Message = error }),
                "Customer and vehicle are not linked" => BadRequest(new { Message = error }),
                "Complaint not found" => NotFound(new { Message = error }),
                _ => StatusCode(500, new { Message = error ?? "Failed to create appointment" })
            };
        }

        return Ok(new { Message = "Appointment created", AppointmentId = appointmentId });
    }

    [HttpPut("{id}")]
    [SwaggerOperation(Summary = "Update endpoint", Description = "Executes the Update endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.AppointmentsManage)]
    public async Task<IActionResult> Update(int id, [FromBody] AppointmentUpdateDTO dto)
    {
        if (id <= 0) return BadRequest(new { Message = "Invalid appointment id" });

        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (success, error) = await _service.UpdateAppointmentAsync(id, dto);

        if (!success)
        {
            return error switch
            {
                "Appointment not found" => NotFound(new { Message = error }),
                "Complaint not found" => NotFound(new { Message = error }),
                "Vehicle not found" => NotFound(new { Message = error }),
                "Customer and vehicle are not linked" => BadRequest(new { Message = error }),
                "Invalid IsActive/date for past appointment" => BadRequest(new { Message = error }),
                _ => StatusCode(500, new { Message = error ?? "Failed to update appointment" })
            };
        }

        return Ok(new { Message = "Appointment updated" });
    }
}
