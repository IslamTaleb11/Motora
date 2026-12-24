using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Parts;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;
using Shared.Enums;
using System.Text;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/parts-brands")]
public class PartBrandsController : ControllerBase
{
    private readonly PartBrandService _service;

    public PartBrandsController(PartBrandService service)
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
    [Authorize(Policy = Permissions.PartBrandsView)]
    public async Task<IActionResult> GetAll([FromQuery] PartBrandQueryDTO query)
    {
        var result = await _service.GetPagedAsync(query);
        return Ok(result);
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportCsv endpoint", Description = "Executes the ExportCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartBrandsExport)]
    public async Task<IActionResult> ExportCsv([FromQuery] string? searchTerm)
    {
        var brands = await _service.GetAllForExportAsync(searchTerm);
        var csv = new StringBuilder();
        csv.AppendLine("Id,Name");

        static string Escape(string value) => $"\"{value.Replace("\"", "\"\"")}\"";

        foreach (var brand in brands)
            csv.AppendLine($"{brand.Id},{Escape(brand.Name)}");

        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "part-brands.csv");
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartBrandsView)]
    public async Task<IActionResult> GetById(int id)
    {
        var brand = await _service.GetByIdAsync(id);
        return brand is null
            ? NotFound(new { Message = "Part brand not found." })
            : Ok(brand);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.PartBrandsManage)]
    public async Task<IActionResult> Create([FromBody] PartBrandCreateDTO dto)
    {
        var (response, brand) = await _service.CreateAsync(dto);

        return response switch
        {
            PartBrandResponse.Success =>
                CreatedAtAction(nameof(GetById), new { id = brand!.Id }, brand),
            PartBrandResponse.InvalidName =>
                BadRequest(new { Message = "Name is required." }),
            PartBrandResponse.DuplicateName =>
                Conflict(new { Message = "A part brand with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to create part brand." })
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
    [Authorize(Policy = Permissions.PartBrandsManage)]
    public async Task<IActionResult> Update(int id, [FromBody] PartBrandUpdateDTO dto)
    {
        var response = await _service.UpdateAsync(id, dto);

        return response switch
        {
            PartBrandResponse.Success => Ok(new { Message = "Part brand updated." }),
            PartBrandResponse.InvalidName => BadRequest(new { Message = "Name is required." }),
            PartBrandResponse.NotFound => NotFound(new { Message = "Part brand not found." }),
            PartBrandResponse.DuplicateName =>
                Conflict(new { Message = "A part brand with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to update part brand." })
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
    [Authorize(Policy = Permissions.PartBrandsManage)]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _service.DeleteAsync(id);

        return response switch
        {
            PartBrandResponse.Success => Ok(new { Message = "Part brand deleted." }),
            PartBrandResponse.NotFound => NotFound(new { Message = "Part brand not found." }),
            _ => StatusCode(500, new { Message = "Failed to delete part brand." })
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
    [Authorize(Policy = Permissions.PartBrandsManage)]
    public async Task<IActionResult> Restore(int id)
    {
        var response = await _service.RestoreAsync(id);

        return response switch
        {
            PartBrandResponse.Success => Ok(new { Message = "Part brand restored." }),
            PartBrandResponse.NotFound => NotFound(new { Message = "Part brand not found." }),
            PartBrandResponse.DuplicateName =>
                Conflict(new { Message = "A part brand with this name already exists." }),
            _ => StatusCode(500, new { Message = "Failed to restore part brand." })
        };
    }
}
