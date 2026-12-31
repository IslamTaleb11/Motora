using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Users;
using BusinessLayer.Enums;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Middleware;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace PresentationLayer.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly UserService _service;

    public UsersController(UserService service)
    {
        _service = service;
    }

    [HttpGet]
    [SwaggerOperation(Summary = "GetUsers endpoint", Description = "Executes the GetUsers endpoint.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize(Policy = Permissions.UsersView)]
    public async Task<IActionResult> GetUsers([FromQuery] UserQueryDTO query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        return Ok(await _service.GetPagedAsync(query));
    }

    [HttpGet("me")]
    [AllowUnverifiedEmail]
    [Authorize(Policy = Permissions.AccountViewOwnProfile)]
    [SwaggerOperation(Summary = "Get the authenticated user's basic profile")]
    [ProducesResponseType(typeof(CurrentUserDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { message = "Authenticated user ID is missing." });

        var user = await _service.GetCurrentUserAsync(userId);
        return user is null
            ? NotFound(new { message = "User not found." })
            : Ok(user);
    }

    [HttpPut("profile")]
    [AllowUnverifiedEmail]
    [Authorize(Policy = Permissions.AccountUpdateOwnProfile)]
    [SwaggerOperation(Summary = "Update the authenticated user's profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProfile([FromBody] UserProfileUpdateDTO dto)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { message = "Authenticated user ID is missing." });

        var result = await _service.UpdateProfileAsync(userId, dto);
        return result switch
        {
            UserProfileUpdateError.None => Ok(new { message = "User profile updated successfully." }),
            UserProfileUpdateError.UserNotFound => NotFound(new { message = "User not found." }),
            UserProfileUpdateError.UserInactive => StatusCode(StatusCodes.Status403Forbidden, new { message = "Inactive users cannot update their profile." }),
            UserProfileUpdateError.EmailAlreadyExists => Conflict(new { message = "Email is already taken." }),
            UserProfileUpdateError.VerificationEmailSendFailed => Ok(new { message = "Profile updated, but the verification email could not be sent. Please resend it." }),
            UserProfileUpdateError.UpdateFailed => StatusCode(StatusCodes.Status502BadGateway, new { message = "Failed to update the profile." }),
            _ => BadRequest(new { message = "Failed to update user profile." })
        };
    }

    [HttpPut("password")]
    [Authorize(Policy = Permissions.AccountUpdateOwnPassword)]
    [SwaggerOperation(Summary = "Update the authenticated user's password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdatePassword([FromBody] UserPasswordUpdateDTO dto)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { message = "Authenticated user ID is missing." });

        var result = await _service.UpdatePasswordAsync(userId, dto);
        return result switch
        {
            UserPasswordUpdateError.None => Ok(new { message = "Password updated successfully." }),
            UserPasswordUpdateError.UserNotFound => NotFound(new { message = "User not found." }),
            UserPasswordUpdateError.UserInactive => StatusCode(StatusCodes.Status403Forbidden, new { message = "Inactive users cannot update their password." }),
            UserPasswordUpdateError.IncorrectOldPassword => BadRequest(new { message = "Old password is incorrect." }),
            _ => BadRequest(new { message = "Failed to update password." })
        };
    }
}
