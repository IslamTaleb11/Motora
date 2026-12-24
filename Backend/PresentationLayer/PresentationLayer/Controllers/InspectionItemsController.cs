using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.InspectionItems;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/inspection-items")]
public sealed class InspectionItemsController : ControllerBase
{
    private readonly InspectionItemService _service;

    public InspectionItemsController(InspectionItemService service)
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
    [Authorize(Policy = Permissions.InspectionItemsView)]
    public async Task<IActionResult> GetAll([FromQuery] InspectionItemQueryDTO query)
    {
        var (items, totalCount) = await _service.GetPagedAsync(query);
        return Ok(new PagedResponseDTO<InspectionItemReadDTO>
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
    [Authorize(Policy = Permissions.InspectionItemsExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var (items, _) = await _service.GetPagedAsync(new InspectionItemQueryDTO
        {
            Page = 1,
            PageSize = int.MaxValue
        });

        var bytes = CsvExportHelper.Build(
            new[] { "Id", "Name", "IsActive" },
            items,
            item => new[]
            {
                item.Id.ToString(),
                item.Name,
                item.IsActive ? "true" : "false"
            });

        return File(bytes, "text/csv", "inspection-items.csv");
    }

    [HttpGet("search")]
    [SwaggerOperation(Summary = "Search endpoint", Description = "Executes the Search endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.InspectionItemsView)]
    public async Task<IActionResult> Search([FromQuery] InspectionItemSearchDTO query)
    {
        if (string.IsNullOrWhiteSpace(query.SearchTerm))
            return BadRequest(new { Message = "SearchTerm is required." });

        var (items, totalCount) = await _service.SearchAsync(query);
        return Ok(new PagedResponseDTO<InspectionItemReadDTO>
        {
            Data = items,
            TotalCount = totalCount,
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
    [Authorize(Policy = Permissions.InspectionItemsView)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null
            ? NotFound(new { Message = "Inspection item not found." })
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
    [Authorize(Policy = Permissions.InspectionItemsManage)]
    public async Task<IActionResult> Create([FromBody] InspectionItemCreateDTO dto)
    {
        var (response, item) = await _service.CreateAsync(dto);
        return response switch
        {
            InspectionItemResponse.Success =>
                CreatedAtAction(nameof(GetById), new { id = item!.Id }, item),
            InspectionItemResponse.InvalidName =>
                BadRequest(new { Message = "Name is required." }),
            InspectionItemResponse.DuplicateName =>
                Conflict(new { Message = "An inspection item with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to create inspection item." })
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
    [Authorize(Policy = Permissions.InspectionItemsManage)]
    public async Task<IActionResult> Update(int id, [FromBody] InspectionItemUpdateDTO dto)
    {
        var (response, item) = await _service.UpdateAsync(id, dto);
        return response switch
        {
            InspectionItemResponse.Success => Ok(item),
            InspectionItemResponse.InvalidName =>
                BadRequest(new { Message = "Name is required." }),
            InspectionItemResponse.NotFound =>
                NotFound(new { Message = "Inspection item not found." }),
            InspectionItemResponse.DuplicateName =>
                Conflict(new { Message = "An inspection item with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to update inspection item." })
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
    [Authorize(Policy = Permissions.InspectionItemsManage)]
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
    [Authorize(Policy = Permissions.InspectionItemsManage)]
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
            InspectionItemResponse.Success => Ok(result.Item),
            InspectionItemResponse.NotFound =>
                NotFound(new { Message = "Inspection item not found." }),
            _ => StatusCode(500, new { Message = "Failed to update inspection item status." })
        };
    }
}
