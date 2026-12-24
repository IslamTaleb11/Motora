using BusinessLayer.Authorization;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using BusinessLayer.DTOs.Customers;
using System.Text;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly BusinessLayer.Services.CustomerService _service;

    public CustomersController(BusinessLayer.Services.CustomerService service)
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
    [Authorize(Policy = Permissions.CustomersView)]
    public async Task<IActionResult> GetAll([FromQuery] CustomerQueryDTO query)
    {
        int page = query.Page;
        int pageSize = query.PageSize;

        var result = await _service.GetPagedAsync(page, pageSize, query.Filter, query.Sort!.Value);

        return Ok(new
        {
            Data = result,
        });
    }

    [HttpGet("search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomersView)]
    public async Task<IActionResult> Search([FromQuery] CustomerQuerySearchDTO query)
   {
        int page = query.Page;
        int pageSize = query.PageSize;

        var (result, total, active, inactive) = await _service.SearchPagedAsync(query.SearchTerm, page, pageSize, query.Filter, query.Sort!.Value);

        return Ok(new
        {
            Data = result,
            TotalCount = total,
            ActiveCount = active,
            InactiveCount = inactive
        });
    }

    [HttpGet("counts")]
    [SwaggerOperation(Summary = "GetCounts endpoint", Description = "Executes the GetCounts endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomersView)]
    public async Task<IActionResult> GetCounts()
    {
        var counts = await _service.GetCountsAsync();
        return Ok(counts);
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomersView)]
    public async Task<IActionResult> GetById(int id)
    {
        var customer = await _service.GetDetailsAsync(id);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomersManage)]
    public async Task<IActionResult> Create([FromBody] BusinessLayer.DTOs.Customers.CustomerCreateDTO dto)
    {
        // DTO validation is handled by [ApiController]
        var id = await _service.AddCustomerAsync(dto);
        if (id == -1)
        {
            return BadRequest(new { message = $"Email '{dto.Email}' is already taken." });
        }
        if (id <= 0)
        {
            return BadRequest(new { message = "Failed to create customer." });
        }

        return Ok(new {message = "Customer created successfully." });
    }

    [HttpPut]
    [SwaggerOperation(Summary = "Update endpoint", Description = "Executes the Update endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomersManage)]
    public async Task<IActionResult> Update([FromBody] CustomerUpdateDTO dto)
    {
        // DTO validation is handled by [ApiController]
        var (success, response) = await _service.UpdateCustomerAsync(dto.Id, dto);
        if (response == Shared.Enums.CustomerUpdateResponseEnum.enResponse.NotFound)
        {
            return NotFound(new {message = "Customer Not Found"});
        }

        if (response == Shared.Enums.CustomerUpdateResponseEnum.enResponse.ExistingEmail)
        {
            return BadRequest(new { message = "Email Already Taken" });
        }

        if (!success)
        {
            return BadRequest();
        }

        return Ok(new { message = response });
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.CustomersExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        // small/medium datasets only - build CSV in memory
        var customers = await _service.GetPagedAsync(1, int.MaxValue, CustomerFilterEnum.CustomerFilter.All, CustomerSortEnum.CustomerSort.CustomerId);

        static string Escape(string? s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        var sb = new StringBuilder();
        sb.AppendLine("Id,CustomerCode,FirstName,LastName,PhoneNumber,SecondaryPhoneNumber,Email,Address,Notes,IsActive,CreatedAt,VehiclesCount,LastVisit");

        foreach (var c in customers)
        {
            var details = await _service.GetDetailsAsync(c.Id);

            sb.AppendLine(string.Join(",",
                c.Id.ToString(),
                Escape(c.CustomerCode),
                Escape(c.FirstName),
                Escape(c.LastName),
                Escape(c.PhoneNumber),
                Escape(details?.SecondaryPhoneNumber),
                Escape(c.Email),
                Escape(details?.Address),
                Escape(details?.Notes),
                c.IsActive ? "true" : "false",
                Escape(details?.CreatedAt.ToString("o")),
                c.VehiclesCount.ToString(),
                Escape(c.LastVisit?.ToString("o"))
            ));
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", "customers.csv");
    }
}
