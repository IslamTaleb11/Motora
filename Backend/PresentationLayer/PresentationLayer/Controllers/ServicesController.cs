using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Services;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/services")]
public sealed class ServicesController : ControllerBase
{
    private readonly ServiceService _service;

    public ServicesController(ServiceService service)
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
    [Authorize(Policy = Permissions.ServicesView)]
    public async Task<IActionResult> GetAll([FromQuery] ServiceQueryDTO query)
    {
        var (items, totalCount) = await _service.GetPagedAsync(query);
        return Ok(new PagedResponseDTO<ServiceReadDTO>
        {
            Data = items,
            TotalCount = totalCount,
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
    [Authorize(Policy = Permissions.ServicesExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var (items, _) = await _service.GetPagedAsync(new ServiceQueryDTO
        {
            Page = 1,
            PageSize = int.MaxValue
        });

        var bytes = CsvExportHelper.Build(
            new[]
            {
                "Id", "Name", "Price", "StandardLaborHours", "IsActive", "CreatedAt", "UpdatedAt"
            },
            items,
            service => new[]
            {
                service.Id.ToString(),
                service.Name,
                service.Price.ToString(),
                service.StandardLaborHours.ToString(),
                service.IsActive ? "true" : "false",
                CsvExportHelper.FormatDate(service.CreatedAt),
                CsvExportHelper.FormatDate(service.UpdatedAt)
            });

        return File(bytes, "text/csv", "services.csv");
    }

    [HttpGet("search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.ServicesView)]
    public async Task<IActionResult> Search([FromQuery] ServiceSearchDTO query)
    {
        if (string.IsNullOrWhiteSpace(query.SearchTerm))
            return BadRequest(new { Message = "SearchTerm is required." });

        var (items, totalCount) = await _service.SearchAsync(query);
        return Ok(new PagedResponseDTO<ServiceReadDTO>
        {
            Data = items,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        });
    }

    [HttpGet("statistics")]
    [SwaggerOperation(Summary = "GetStatistics endpoint", Description = "Executes the GetStatistics endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.ServicesView)]
    public async Task<IActionResult> GetStatistics()
    {
        return Ok(await _service.GetStatisticsAsync());
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.ServicesView)]
    public async Task<IActionResult> GetById(int id)
    {
        var service = await _service.GetByIdAsync(id);
        return service is null
            ? NotFound(new { Message = "Service not found." })
            : Ok(service);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.ServicesManage)]
    public async Task<IActionResult> Create([FromBody] ServiceCreateDTO dto)
    {
        var (response, service) = await _service.CreateAsync(dto);
        return response switch
        {
            ServiceResponse.Success =>
                CreatedAtAction(nameof(GetById), new { id = service!.Id }, service),
            ServiceResponse.InvalidName =>
                BadRequest(new { Message = "Name is required." }),
            ServiceResponse.InvalidPrice =>
                BadRequest(new { Message = "Price must be zero or greater." }),
            ServiceResponse.DuplicateName =>
                Conflict(new { Message = "A service with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to create service." })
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
    [Authorize(Policy = Permissions.ServicesManage)]
    public async Task<IActionResult> Update(int id, [FromBody] ServiceUpdateDTO dto)
    {
        var (response, service) = await _service.UpdateAsync(id, dto);
        return response switch
        {
            ServiceResponse.Success => Ok(service),
            ServiceResponse.InvalidName =>
                BadRequest(new { Message = "Name is required." }),
            ServiceResponse.InvalidPrice =>
                BadRequest(new { Message = "Price must be zero or greater." }),
            ServiceResponse.NotFound =>
                NotFound(new { Message = "Service not found." }),
            ServiceResponse.DuplicateName =>
                Conflict(new { Message = "A service with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to update service." })
        };
    }

    [HttpPatch("{id:int}/activate")]
    [SwaggerOperation(Summary = "Activate endpoint", Description = "Executes the Activate endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.ServicesManage)]
    public async Task<IActionResult> Activate(int id)
    {
        return await SetActivationAsync(id, true);
    }

    [HttpPatch("{id:int}/deactivate")]
    [SwaggerOperation(Summary = "Deactivate endpoint", Description = "Executes the Deactivate endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.ServicesManage)]
    public async Task<IActionResult> Deactivate(int id)
    {
        return await SetActivationAsync(id, false);
    }

    private async Task<IActionResult> SetActivationAsync(int id, bool activate)
    {
        var result = activate
            ? await _service.ActivateAsync(id)
            : await _service.DeactivateAsync(id);

        return result.Response switch
        {
            ServiceResponse.Success => Ok(result.Service),
            ServiceResponse.NotFound =>
                NotFound(new { Message = "Service not found." }),
            _ => StatusCode(500, new { Message = "Failed to update service status." })
        };
    }
}
