using BusinessLayer.Authorization;
using BusinessLayer.DTOs.GeneralSettings;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/general-settings")]
public sealed class GeneralSettingsController : ControllerBase
{
    private readonly GeneralSettingsService _service;

    public GeneralSettingsController(GeneralSettingsService service)
    {
        _service = service;
    }

    [HttpGet]
    [SwaggerOperation(
        Summary = "Get general settings",
        Description = "Gets the configured timezone, date and time formats, currency, and distance unit.")]
    [ProducesResponseType(typeof(GeneralSettingsDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.SettingsView)]
    public async Task<IActionResult> GetGeneralSettings()
    {
        var result = await _service.GetGeneralSettingsAsync();
        return Ok(result);
    }

    [HttpPut]
    [SwaggerOperation(
        Summary = "Create or update general settings",
        Description = "Creates the global settings record or updates the existing record.")]
    [ProducesResponseType(typeof(GeneralSettingsDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize(Policy = Permissions.SettingsManage)]
    public async Task<IActionResult> CreateOrUpdate([FromBody] GeneralSettingsUpdateDTO request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.CreateOrUpdateAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// Read-only formatting settings for any authenticated staff member so the UI
    /// can render dates/times/currency while the full settings module stays hidden.
    /// </summary>
    [HttpGet("display")]
    [SwaggerOperation(
        Summary = "Get display formatting settings",
        Description = "Returns timezone, date/time formats, currency, and distance unit for UI formatting.")]
    [ProducesResponseType(typeof(GeneralSettingsDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize(Policy = Permissions.SettingsDisplay)]
    public async Task<IActionResult> GetDisplaySettings()
    {
        var result = await _service.GetGeneralSettingsAsync();
        return Ok(result);
    }
}
