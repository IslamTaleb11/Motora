using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Parts;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
using PresentationLayer.Helpers;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/part-categories")]
public class PartCategoriesController : ControllerBase
{
    private readonly PartCategoryService _service;

    public PartCategoriesController(PartCategoryService service)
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
    [Authorize(Policy = Permissions.PartCategoriesView)]
    public async Task<IActionResult> GetAll([FromQuery] PartCategoryQueryDTO query)
    {
        var result = await _service.GetPagedAsync(query);
        return Ok(result);
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartCategoriesExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var result = await _service.GetPagedAsync(new PartCategoryQueryDTO
        {
            PageNumber = 1,
            PageSize = int.MaxValue
        });

        var bytes = CsvExportHelper.Build(
            new[] { "Id", "Name" },
            result.Data,
            category => new[]
            {
                category.Id.ToString(),
                category.Name
            });

        return File(bytes, "text/csv", "part-categories.csv");
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartCategoriesView)]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _service.GetByIdAsync(id);
        return category is null
            ? NotFound(new { Message = "Part category not found." })
            : Ok(category);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartCategoriesManage)]
    public async Task<IActionResult> Create([FromBody] PartCategoryCreateDTO dto)
    {
        var (response, category) = await _service.CreateAsync(dto);

        return response switch
        {
            PartCategoryResponse.Success =>
                CreatedAtAction(nameof(GetById), new { id = category!.Id }, category),
            PartCategoryResponse.InvalidName =>
                BadRequest(new { Message = "Name is required." }),
            PartCategoryResponse.DuplicateName =>
                Conflict(new { Message = "A part category with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to create part category." })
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
    [Authorize(Policy = Permissions.PartCategoriesManage)]
    public async Task<IActionResult> Update(int id, [FromBody] PartCategoryUpdateDTO dto)
    {
        var response = await _service.UpdateAsync(id, dto);

        return response switch
        {
            PartCategoryResponse.Success => Ok(new { Message = "Part category updated." }),
            PartCategoryResponse.InvalidName => BadRequest(new { Message = "Name is required." }),
            PartCategoryResponse.NotFound => NotFound(new { Message = "Part category not found." }),
            PartCategoryResponse.DuplicateName =>
                Conflict(new { Message = "A part category with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to update part category." })
        };
    }

    [HttpDelete("{id:int}")]
    [SwaggerOperation(Summary = "Delete endpoint", Description = "Executes the Delete endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartCategoriesManage)]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _service.DeleteAsync(id);

        return response switch
        {
            PartCategoryResponse.Success => Ok(new { Message = "Part category deleted." }),
            PartCategoryResponse.NotFound => NotFound(new { Message = "Part category not found." }),
            _ => StatusCode(500, new { Message = "Failed to delete part category." })
        };
    }

    [HttpPatch("{id:int}/restore")]
    [SwaggerOperation(Summary = "Restore endpoint", Description = "Executes the Restore endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartCategoriesManage)]
    public async Task<IActionResult> Restore(int id)
    {
        var response = await _service.RestoreAsync(id);

        return response switch
        {
            PartCategoryResponse.Success => Ok(new { Message = "Part category restored." }),
            PartCategoryResponse.NotFound => NotFound(new { Message = "Part category not found." }),
            PartCategoryResponse.DuplicateName =>
                Conflict(new { Message = "A part category with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to restore part category." })
        };
    }
}
