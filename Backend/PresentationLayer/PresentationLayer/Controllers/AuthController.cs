using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Auth;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Http;
using BusinessLayer.DTOs.Common;
using PresentationLayer.Middleware;

namespace PresentationLayer.Controllers;

// Door: only HTTP, no database here.
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }


    [HttpPost("register")]
    [AllowAnonymous]
    [SwaggerOperation(Summary = "Register a new user account")]
    [ProducesResponseType(typeof(AuthTokensResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status400BadRequest)]
    [EnableRateLimiting("RegisterPolicy")]
    public async Task<IActionResult> Register(RegistrationRequestDTO dto)
    {
        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        string? device = Request.Headers.UserAgent.ToString();

        var (ok, message, accessToken, refreshToken) = await _auth.Register(dto, ip, device);

        if (!ok)
            return BadRequest(new MessageResponseDTO { Message = message });

        return Ok(new AuthTokensResponseDTO { Message = message, AccessToken = accessToken, RefreshToken = refreshToken });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [SwaggerOperation(Summary = "Authenticate user and return access and refresh tokens")]
    [ProducesResponseType(typeof(AuthTokensResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status400BadRequest)]
    [EnableRateLimiting("LoginPolicy")]
    public async Task<IActionResult> Login(LoginRequestDTO dto)
    {
        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        string? device = Request.Headers.UserAgent.ToString();

        var (ok, message, accessToken, refreshToken) = await _auth.Login(dto, ip, device);

        if (!ok)
            return Unauthorized(new MessageResponseDTO { Message = message });

        return Ok(new AuthTokensResponseDTO { Message = message, AccessToken = accessToken, RefreshToken = refreshToken });
    }

    [HttpPost("verify-email")]
    [AllowAnonymous]
    [AllowUnverifiedEmail]
    [SwaggerOperation(Summary = "Verify email using token from verification link")]
    [ProducesResponseType(typeof(AuthTokensResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmail(BusinessLayer.DTOs.Auth.EmailVerifiedRequestDTO dto)
    {
        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        string? device = Request.Headers.UserAgent.ToString();

        var (ok, message, accessToken, refreshToken) = await _auth.VerifyEmail(dto.Token, ip, device);
        if (!ok)
            return BadRequest(new MessageResponseDTO { Message = message });
        return Ok(new AuthTokensResponseDTO { Message = message, AccessToken = accessToken, RefreshToken = refreshToken });
    }



    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [EnableRateLimiting("ForgotPasswordPolicy")]
    [SwaggerOperation(Summary = "Request a password reset link; generic response returned regardless of account existence")]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ForgotPassword(BusinessLayer.DTOs.Auth.ForgotPasswordRequestDTO dto)
    {
        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        string? device = Request.Headers.UserAgent.ToString();

        var (ok, message) = await _auth.ForgotPassword(dto.Email);
        if (!ok)
            return BadRequest(new MessageResponseDTO { Message = message });
        return Ok(new MessageResponseDTO { Message = message });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    [SwaggerOperation(Summary = "Reset user password using a valid reset token")]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword(BusinessLayer.DTOs.Auth.ResetPasswordRequestDTO dto)
    {
        var (ok, message) = await _auth.ResetPassword(dto.Token, dto.Password);
        if (!ok)
            return BadRequest(new MessageResponseDTO { Message = message });
        return Ok(new MessageResponseDTO { Message = message });
    }

    [EnableRateLimiting("ResendVerificationPolicy")]
    [AllowAnonymous]
    [AllowUnverifiedEmail]
    [HttpPost("resend-verification")]
    [SwaggerOperation(Summary = "Resend email verification link; generic response returned regardless of account existence")]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResendVerification(ResendVerificationRequestDTO dto)
    {
        var (ok, message) = await _auth.ResendVerification(dto.Email);
        if (!ok)
            return BadRequest(new MessageResponseDTO { Message = message });
        return Ok(new MessageResponseDTO { Message = message });
    }

    [HttpPost("logout")]
    [Authorize(Policy = Permissions.AccountLogout)]
    [SwaggerOperation(Summary = "Logout by revoking the provided refresh token")]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Logout(LogoutRequestDTO dto)
    {
        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        var (ok, message) = await _auth.Logout(dto.RefreshToken, ip);
        if (!ok)
        {
            return BadRequest(new MessageResponseDTO { Message = message });
        }
        return Ok(new MessageResponseDTO { Message = message });
    }

    [HttpPost("refresh-token")]
    [SwaggerOperation(Summary = "Exchange a refresh token for a new access token and rotated refresh token")]
    [ProducesResponseType(typeof(AuthTokensResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(MessageResponseDTO), StatusCodes.Status400BadRequest)]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken(RefreshTokenRequestDTO dto)
    {
        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        var (ok, message, accessToken, refreshToken) = await _auth.RefreshToken(dto.RefreshToken, ip);
        if (!ok)
        {
            return Unauthorized(new MessageResponseDTO { Message = message });
        }
        return Ok(new AuthTokensResponseDTO { Message = message, AccessToken = accessToken, RefreshToken = refreshToken });
    }
}