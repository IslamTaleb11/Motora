using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Employees;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PresentationLayer.Helpers;
using Shared.Enums;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/employees")]
public sealed class EmployeesController : ControllerBase
{
    private readonly EmployeeService _service;

    public EmployeesController(EmployeeService service)
    {
        _service = service;
    }

    [HttpGet]
    [SwaggerOperation(Summary = "GetEmployees endpoint", Description = "Executes the GetEmployees endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.EmployeesView)]
    public async Task<IActionResult> GetEmployees([FromQuery] EmployeeFilterRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var employeeId = User.IsInRole(nameof(RoleEnum.Mechanic))
            ? AuthenticatedUserClaims.GetEmployeeId(User)
            : null;
        return Ok(await _service.GetManagementPageAsync(request, employeeId));
    }

    [HttpGet("export/csv")]
    [SwaggerOperation(Summary = "ExportAllCsv endpoint", Description = "Executes the ExportAllCsv endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.EmployeesExport)]
    public async Task<IActionResult> ExportAllCsv()
    {
        var result = await _service.GetManagementPageAsync(new EmployeeFilterRequest
        {
            PageNumber = 1,
            PageSize = int.MaxValue,
            Status = EmployeeFilterEnum.EmployeeFilter.All
        });

        var bytes = CsvExportHelper.Build(
            new[]
            {
                "EmployeeId", "UserId", "FullName", "Email", "PhoneNumber",
                "Role", "IsActive", "CompensationType", "CompensationAmount"
            },
            result.Items,
            employee => new[]
            {
                employee.EmployeeId.ToString(),
                employee.UserId.ToString(),
                employee.FullName,
                employee.Email,
                employee.PhoneNumber,
                employee.RoleName,
                employee.IsActive ? "true" : "false",
                employee.Compensation?.CompensationType.ToString() ?? string.Empty,
                employee.Compensation?.Amount.ToString() ?? string.Empty
            });

        return File(bytes, "text/csv", "employees.csv");
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "GetById endpoint", Description = "Executes the GetById endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.EmployeesView)]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { Message = "Employee ID must be greater than zero." });

        var employeeId = User.IsInRole(nameof(RoleEnum.Mechanic))
            ? AuthenticatedUserClaims.GetEmployeeId(User)
            : null;
        var employee = await _service.GetManagementByIdAsync(id, employeeId);
        return employee is null
            ? NotFound(new { Message = "Employee not found." })
            : Ok(employee);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create endpoint", Description = "Executes the Create endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.EmployeesCreate)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.CreateManagementAsync(request);
        return result.Result switch
        {
            EmployeeOperationResult.Success =>
                CreatedAtAction(nameof(GetById), new { id = result.EmployeeId }, new { Message = "Employee compensation created successfully." }),
            EmployeeOperationResult.NotFound => NotFound(new { Message = "Employee not found." }),
            EmployeeOperationResult.CompensationAlreadyExists => Conflict(new { Message = "The employee already has a compensation configuration." }),
            EmployeeOperationResult.InvalidCompensation => BadRequest(new { Message = "Compensation type and amount are invalid." }),
            _ => StatusCode(500, new { Message = "Failed to create employee." })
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
    [Authorize(Policy = Permissions.EmployeesEdit)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeRequest request)
    {
        if (id <= 0)
            return BadRequest(new { Message = "Employee ID must be greater than zero." });
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.UpdateManagementAsync(id, request);
        return result.Result switch
        {
            EmployeeOperationResult.Success => Ok(new { Message = "Employee updated successfully." }),
            EmployeeOperationResult.NotFound => NotFound(new { Message = "Employee not found." }),
            EmployeeOperationResult.RoleNotFound => NotFound(new { Message = "Role not found or not valid for employee assignment." }),
            EmployeeOperationResult.InvalidCompensation => BadRequest(new { Message = "Compensation type and amount are invalid." }),
            EmployeeOperationResult.ConcurrencyConflict => Conflict(new { Message = "The employee was modified by another request. Reload and try again." }),
            _ => StatusCode(500, new { Message = "Failed to update employee." })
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
    [Authorize(Policy = Permissions.EmployeesEdit)]
    public async Task<IActionResult> Activate(int id)
    {
        var result = await _service.ActivateAsync(id);
        return result switch
        {
            EmployeeOperationResult.Success => NoContent(),
            EmployeeOperationResult.NotFound => NotFound(new { Message = "Employee not found." }),
            _ => StatusCode(500, new { Message = "Failed to activate employee." })
        };
    }

    [HttpPatch("{id:int}/deactivate")]
    [SwaggerOperation(Summary = "Deactivate endpoint", Description = "Executes the Deactivate endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.EmployeesEdit)]
    public async Task<IActionResult> Deactivate(int id)
    {
        var result = await _service.DeactivateAsync(id);
        return result switch
        {
            EmployeeOperationResult.Success => NoContent(),
            EmployeeOperationResult.NotFound => NotFound(new { Message = "Employee not found." }),
            _ => StatusCode(500, new { Message = "Failed to deactivate employee." })
        };
    }
}
