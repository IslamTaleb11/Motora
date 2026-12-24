using BusinessLayer.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
using BusinessLayer.Services;
using BusinessLayer.DTOs.Customers;
using System.Text;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CustomerComplaintsController : ControllerBase
{
    private readonly CustomerComplaintService _service;

    public CustomerComplaintsController(CustomerComplaintService service)
    {
        _service = service;
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerComplaintsExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        // build CSV in memory for small/medium datasets
        var dto = new BusinessLayer.DTOs.Customers.CustomerComplaintListDTO
        {
            Filter = CustomerFilterEnum.CustomerFilter.All,
            Page = 1,
            PageSize = int.MaxValue
        };

        var items = await _service.GetPagedAsync(dto);

        static string Escape(string? s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        var sb = new StringBuilder();
        sb.AppendLine("Id,Name,Description,IsActive");

        foreach (var c in items)
        {
            sb.AppendLine(string.Join(",",
                c.Id.ToString(),
                Escape(c.Name),
                Escape(c.Description),
                c.IsActive ? "true" : "false"
            ));
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", "customer_complaints.csv");
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerComplaintsManage)]
    public async Task<IActionResult> Create([FromBody] CustomerComplaintCreateDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var id = await _service.CreateAsync(dto);
        if (id == -1) return Conflict(new { Message = "Complaint name already exists" });
        if (id == 0) return StatusCode(500, new { Message = "Failed to create complaint" });

        return Ok(new { Message = "Complaint created", Id = id });
    }

    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Get endpoint", Description = "Executes the Get endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerComplaintsView)]
    public async Task<IActionResult> Get(int id)
    {
        if (id <= 0) return BadRequest(new { Message = "Invalid id" });
        var model = await _service.GetByIdAsync(id);
        if (model == null) return NotFound(new { Message = "Complaint not found" });
        return Ok(model);
    }

    [HttpGet]
    [SwaggerOperation(Summary = "GetPaged endpoint", Description = "Executes the GetPaged endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerComplaintsView)]
    public async Task<IActionResult> GetPaged([FromQuery] BusinessLayer.DTOs.Customers.CustomerComplaintListDTO dto)
    {
        if (dto == null) dto = new BusinessLayer.DTOs.Customers.CustomerComplaintListDTO();

        // validate DTO paging
        if (dto.Page <= 0) return BadRequest(new { Message = "Page must be greater than 0" });
        if (dto.PageSize <= 0 || dto.PageSize > 200) return BadRequest(new { Message = "PageSize must be between 1 and 200" });

        var items = await _service.GetPagedAsync(dto);
        return Ok(new { Data = items });
    }

    [HttpGet("search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerComplaintsView)]
    public async Task<IActionResult> Search([FromQuery] BusinessLayer.DTOs.Customers.CustomerComplaintSearchDTO dto)
    {
        if (dto == null) return BadRequest(new { Message = "Invalid request" });

        // enforce DTO validation (SearchTerm required)
        if (!ModelState.IsValid) return BadRequest(ModelState);

        // validate DTO paging
        if (dto.Page <= 0) return BadRequest(new { Message = "Page must be greater than 0" });
        if (dto.PageSize <= 0 || dto.PageSize > 200) return BadRequest(new { Message = "PageSize must be between 1 and 200" });

        var (items, total, active, inactive) = await _service.SearchAsync(dto);
        return Ok(new { Data = items, Total = total, Active = active, Inactive = inactive });
    }

    [HttpGet("count")]
    [SwaggerOperation(Summary = "Count endpoint", Description = "Executes the Count endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerComplaintsView)]
    public async Task<IActionResult> Count([FromQuery] BusinessLayer.DTOs.Customers.CustomerComplaintCountDTO dto)
    {
        if (dto == null) dto = new BusinessLayer.DTOs.Customers.CustomerComplaintCountDTO();

        var (total, active, inactive) = await _service.CountBreakdownAsync(dto);
        return Ok(new { Total = total, Active = active, Inactive = inactive });
    }

    [HttpPut("{id}")]
    [SwaggerOperation(Summary = "Update endpoint", Description = "Executes the Update endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerComplaintsManage)]
    public async Task<IActionResult> Update(int id, [FromBody] CustomerComplaintUpdateDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id <= 0) return BadRequest(new { Message = "Invalid id" });

        var success = await _service.UpdateAsync(id, dto);
        if (!success) return NotFound(new { Message = "Complaint not found or name already taken" });
        return Ok(new { Message = "Complaint updated" });
    }

    [HttpPut("{id}/inactivate")]
    [SwaggerOperation(Summary = "Inactivate endpoint", Description = "Executes the Inactivate endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerComplaintsManage)]
    public async Task<IActionResult> Inactivate(int id)
    {
        if (id <= 0) return BadRequest(new { Message = "Invalid id" });
        var success = await _service.InactivateAsync(id);
        if (!success) return NotFound(new { Message = "Complaint not found or already inactive" });
        return Ok(new { Message = "Complaint inactivated" });
    }

    [HttpPut("{id}/activate")]
    [SwaggerOperation(Summary = "Activate endpoint", Description = "Executes the Activate endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomerComplaintsManage)]
    public async Task<IActionResult> Activate(int id)
    {
        if (id <= 0) return BadRequest(new { Message = "Invalid id" });
        var success = await _service.ActivateAsync(id);
        if (!success) return NotFound(new { Message = "Complaint not found or already active" });
        return Ok(new { Message = "Complaint activated" });
    }
}
