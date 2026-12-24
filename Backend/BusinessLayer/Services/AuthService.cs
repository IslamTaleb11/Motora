using System.Transactions;
using Microsoft.Extensions.Caching.Memory;
using BusinessLayer.DTOs.Auth;
using BusinessLayer.Enums;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Shared.Enums;
using BusinessLayer.Brevo;

namespace BusinessLayer.Services;

// Waiter: only rules here, no _context.
public class AuthService
{
    private readonly AuthRepository _repo;
    private readonly string _jwtKey;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _accessMinutes;
    private readonly int _refreshMinutes;
    private readonly Microsoft.Extensions.Caching.Memory.IMemoryCache _cache;
    private readonly IEmailService _brevoEmailService;
    private readonly EmailService _emailService;
    private readonly string _frontendUrl;

    public AuthService(AuthRepository repo, IConfiguration configuration, Microsoft.Extensions.Caching.Memory.IMemoryCache cache
        , IEmailService brevoEmailService, EmailService emailService)
    {
        _repo = repo;
        _cache = cache;
        _brevoEmailService = brevoEmailService;
        _emailService = emailService;
        _frontendUrl = configuration["FrontendUrl"]
            ?? throw new InvalidOperationException("FrontendUrl missing");
        _jwtKey = configuration["JwtOptions:SecurityKey"]
            ?? throw new InvalidOperationException("JwtOptions:SecurityKey missing");
        _issuer = configuration["JwtOptions:Issuer"] ?? "Motora";
        _audience = configuration["JwtOptions:Audience"] ?? "Motora";
        _accessMinutes = int.TryParse(configuration["JwtOptions:ExpiresInMinutes"], out int am) ? am : 15;
        _refreshMinutes = int.TryParse(configuration["JwtOptions:RefreshTokenExpiresInMinutes"], out int rm) ? rm : 10080;
    }

    public async Task<List<BusinessLayer.DTOs.Auth.RoleDTO>> GetRolesAsync()
    {
        var roles = await _repo.GetAllRolesAsync();
        return roles.Select(r => new BusinessLayer.DTOs.Auth.RoleDTO { Id = r.Id, Name = r.Name }).ToList();
    }

    // Password validation is handled by DTO DataAnnotations; controller will reject invalid models.

    public async Task<(bool ok, string message)> ResetPassword(string token, string newPassword)
    {        

        string tokenHash = Helper.ComputeSha256Hash(token);
        var user = await _repo.GetUserByPasswordResetTokenHash(tokenHash);
        if (user == null)
            return (false, "Invalid or expired reset token.");

        if (user.PasswordResetTokenExpiresAt == null || user.PasswordResetTokenExpiresAt < DateTime.UtcNow)
            return (false, "Reset token has expired.");

        // Password validation is handled by DTO DataAnnotations at the controller level.

        // Update password and clear reset token (stage only then save)
        var newPasswordHash = PasswordHasher.Hash(newPassword);
        await _repo.UpdateUserPasswordAndClearReset(user.Id, newPasswordHash);
        await _repo.SaveChangesAsync();

        return (true, "Password has been reset successfully.");
    }

    public async Task PrepareAndSendVerificationEmailAsync(string email, string firstName, string lastName, string token)
    {
        var verificationLink = $"{_frontendUrl}/verify-email?token={Uri.EscapeDataString(token)}";
        await _brevoEmailService.SendEmailAsync(
            email,
            $"{firstName} {lastName}",
            "Verify Your Email",
            "",
            verificationLink);
    }

    public async Task<(bool ok, string message, string? accessToken, string? refreshToken)> Register(
        RegistrationRequestDTO dto, string ip = "unknown", string? device = null)
    {
        string email = dto.Email.Trim();
        if (await _repo.EmailExists(email))
            return (false, "Email already exists", null, null);

        const RoleEnum defaultRole = RoleEnum.Pending;
        int roleId = (int)defaultRole;
        string roleName = defaultRole.ToString();

        var person = new DataAccessLayer.Entities.Person
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            BirthDate = dto.BirthDate,
            Address = dto.Address,
            Phone = dto.Phone
        };

        // Password validation is handled by DTO DataAnnotations at the controller level.

        // Generate verification token (valid 24h). Hash it before registering.
        string token = Guid.NewGuid().ToString("N");
        string tokenHash = Helper.ComputeSha256Hash(token);

        var user = new DataAccessLayer.Entities.User
        {
            Email = email,
            PasswordHash = PasswordHasher.Hash(dto.Password),
            EmailVerificationTokenHash = tokenHash,
            EmailVerificationTokenExpiresAt = DateTime.UtcNow.AddHours(24)
        };

        using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        int rows = await _repo.Register(person, user);
        if (rows <= 0)
            return (false, "Failed to register user", null, null);

        int? employeeId = await _repo.AddEmployee(user.Id, roleId);
        if (employeeId == null)
            return (false, "Failed to create employee", null, null);

        // The email link opens the frontend verification route. The frontend then
        // posts the token to /api/auth/verify-email.
        await PrepareAndSendVerificationEmailAsync(email, dto.FirstName, dto.LastName, token);


        // Refresh: plain to user, SHA256 hash to DB.
        string refreshPlain = Helper.GenerateRefreshToken();
        string refreshHash = Helper.ComputeSha256Hash(refreshPlain);
        await _repo.CreateRefreshToken(
            user.Id, refreshHash, DateTime.UtcNow.AddMinutes(_refreshMinutes), ip, device);

        await _repo.SaveChangesAsync();
        scope.Complete();

        // Config keys must match appsettings "JwtOptions" section.
        var claims = BuildClaims(user.Id, employeeId.Value, roleId, roleName, null);

        string accessToken = Helper.GenerateJWT(claims, _jwtKey, _issuer, _audience, _accessMinutes);

        return (true, "User registered. Check your email to verify.", accessToken, refreshPlain);
    }

    public async Task<(bool ok, string message, string? accessToken, string? refreshToken)> Login(
        LoginRequestDTO dto, string ip = "unknown", string? device = null)
    {
        var email = dto.Email.Trim();

        // Per-account lockout (in-memory cache)
        var lockUntil = _cache.Get<DateTimeOffset?>($"lockout:{email}");
        if (lockUntil.HasValue && lockUntil.Value > DateTimeOffset.UtcNow)
        {
            return (false, "Account is temporarily locked due to multiple failed login attempts. Try again later.", null, null);
        }

        var (userId, passwordHash, roleId, roleName, emailVerifiedAt) = await _repo.GetUserByEmail(email);
        if (userId <= 0)
            return (false, "Invalid email or password", null, null);

        if (!PasswordHasher.Verify(dto.Password, passwordHash))
        {
            // increment failed attempts in cache
            var failKey = $"fail:{email}";
            var attempts = (_cache.Get<int?> (failKey) ?? 0) + 1;
            var cacheEntryOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
            };
            _cache.Set(failKey, attempts, cacheEntryOptions);

            if (attempts >= 5)
            {
                // exponential backoff in minutes
                var backoff = Math.Min(60, (int)Math.Pow(2, attempts - 5));
                _cache.Set($"lockout:{email}", DateTimeOffset.UtcNow.AddMinutes(backoff), TimeSpan.FromMinutes(backoff));
            }

            return (false, "Invalid email or password", null, null);
        }

        if (emailVerifiedAt == null)
            return (false, "Please verify your email first. Check your inbox for the verification link.", null, null);

        if (roleName.IsNullOrEmpty())
        {
            return (false, "User role not found", null, null);
        }

        int? employeeId = await _repo.GetEmployeeIdByUserId(userId);
        if (employeeId == null)
        {
            return (false, "Employee not found", null, null);
        }

        var claims = BuildClaims(userId, employeeId.Value, roleId, roleName, emailVerifiedAt);
        string accessToken = Helper.GenerateJWT(claims, _jwtKey, _issuer, _audience, _accessMinutes);
        // Refresh: plain to user, SHA256 hash to DB. New row per device, old sessions untouched.
        // On successful login clear failed attempts / lockout
        _cache.Remove($"fail:{email}");
        _cache.Remove($"lockout:{email}");

        string refreshPlain = Helper.GenerateRefreshToken();
        string refreshHash = Helper.ComputeSha256Hash(refreshPlain);
        await _repo.CreateRefreshToken(
            userId, refreshHash, DateTime.UtcNow.AddMinutes(_refreshMinutes), ip, device);
        await _repo.SaveChangesAsync();

        return (true, "Login successful", accessToken, refreshPlain);
    }

    public async Task<(bool ok, string message)> Logout(string refreshToken, string ip)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return (false, "Refresh token is required");
        string refreshHash = Helper.ComputeSha256Hash(refreshToken);
        await _repo.RevokeRefreshToken(refreshHash, (byte)RefreshTokenRevokedReason.Logout, ip);
        // Idempotent: already-revoked/invalid/expired still means logged out.
        return (true, "Logout successful");
    }

    public async Task<(bool ok, string message, string? accessToken, string? refreshToken)> RefreshToken(string refreshToken, string ip)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return (false, "Refresh token is required", null, null);

        string oldHash = Helper.ComputeSha256Hash(refreshToken);
        string refreshPlain = Helper.GenerateRefreshToken();
        string newRefreshHash = Helper.ComputeSha256Hash(refreshPlain);

        int? userId = await _repo.RotateRefreshToken(oldHash, newRefreshHash,
            DateTime.UtcNow.AddMinutes(_refreshMinutes), (byte)RefreshTokenRevokedReason.Rotated, ip);

        if (userId == null)
            return (false, "Invalid refresh token", null, null);

        var (roleId, roleName) = await _repo.GetRoleByUserId(userId.Value);
        if (roleId <= 0 || string.IsNullOrEmpty(roleName))
            return (false, "User role not found", null, null);

        int? employeeId = await _repo.GetEmployeeIdByUserId(userId.Value);
        if (employeeId == null)
            return (false, "Employee not found", null, null);

        var user = await _repo.GetUserById(userId.Value);
        var emailVerifiedAt = user?.EmailVerifiedAt;

        var claims = BuildClaims(userId.Value, employeeId.Value, roleId, roleName, emailVerifiedAt);
        string accessToken = Helper.GenerateJWT(claims, _jwtKey, _issuer, _audience, _accessMinutes);

        return (true, "Token refreshed", accessToken, refreshPlain);
    }

    public async Task<(bool ok, string message, string? accessToken, string? refreshToken)> VerifyEmail(string token, string ip = "unknown", string? device = null)
    {
        string tokenHash = Helper.ComputeSha256Hash(token);
        var user = await _repo.GetUserByTokenHash(tokenHash);
        if (user == null)
            return (false, "Invalid or expired verification link.", null, null);

        if (user.EmailVerificationTokenExpiresAt == null || user.EmailVerificationTokenExpiresAt < DateTime.UtcNow)
            return (false, "Verification link has expired.", null, null);
        if (user.EmailVerifiedAt != null)
            return (false, "Verification link has already been used.", null, null);


        await _repo.ClearEmailVerificationToken(user.Id);

        var verifiedUser = await _repo.GetUserById(user.Id);
        if (verifiedUser == null)
            return (false, "User not found.", null, null);

        var (roleId, roleName) = await _repo.GetRoleByUserId(user.Id);
        if (roleId <= 0 || string.IsNullOrEmpty(roleName))
            return (false, "User role not found.", null, null);

        int? employeeId = await _repo.GetEmployeeIdByUserId(user.Id);
        if (employeeId == null)
            return (false, "Employee not found.", null, null);

        var claims = BuildClaims(user.Id, employeeId.Value, roleId, roleName, verifiedUser.EmailVerifiedAt);
        string newAccessToken = Helper.GenerateJWT(claims, _jwtKey, _issuer, _audience, _accessMinutes);

        string refreshPlain = Helper.GenerateRefreshToken();
        string refreshHash = Helper.ComputeSha256Hash(refreshPlain);
        await _repo.CreateRefreshToken(user.Id, refreshHash, DateTime.UtcNow.AddMinutes(_refreshMinutes), ip, device);
        await _repo.SaveChangesAsync();

        return (true, "Email verified successfully.", newAccessToken, refreshPlain);
    }


    public async Task<(bool ok, string message)> ForgotPassword(string email)
    {
        var normalized = email.Trim();

        // per-email cooldown using in-memory cache
        if (_cache.TryGetValue($"forgot:{normalized}", out _))
        {
            return (false, "If an account with that email exists, a password reset link has been sent.");
        }

        var user = await _repo.GetUserByEmailForPasswordReset(normalized);

        if (user == null)
        {
            return (false, "If an account with that email exists, a password reset link has been sent.");
        }

        string token = Guid.NewGuid().ToString("N");
        string tokenHash = Helper.ComputeSha256Hash(token);
        user.PasswordResetTokenHash = tokenHash;
        user.PasswordResetTokenExpiresAt = DateTime.UtcNow.AddHours(24);

        using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
        // Stage update of only the password-reset fields (doesn't save yet)
        await _repo.UpdateUserPasswordReset(user.Id, tokenHash, user.PasswordResetTokenExpiresAt);
        try
        {
            await _emailService.SendPasswordResetEmail(email.Trim(), token);
            // Persist staged DB changes now that email was sent successfully
            await _repo.SaveChangesAsync();
            // set per-email cooldown
            _cache.Set($"forgot:{normalized}", true, TimeSpan.FromMinutes(1));
            scope.Complete();
            return (true, "Password reset link sent. Check your inbox.");
        }
        catch (Exception)
        {
            // If email sending failed, do not call SaveChanges; transaction will be rolled back on dispose.
            return (false, "Failed to send password reset email.");
        }
    }


    public async Task<(bool ok, string message)> ResendVerification(string email)
    {
        var normalized = email.Trim();

        // per-email cooldown
        if (_cache.TryGetValue($"resend:{normalized}", out _))
        {
            return (false, "If an account with that email exists, a verification link would be sent.");
        }

        var (userId, _, _, _, emailVerifiedAt) = await _repo.GetUserByEmail(normalized);
        if (userId <= 0)
            return (false, "If an account with that email exists, a verification link would be sent.");

        if (emailVerifiedAt.HasValue)
            return (false, "This email is already verified.");

        var user = await _repo.GetUserById(userId);
        if (user == null)
            return (false, "User not found.");
        //if (user.EmailVerificationTokenExpiresAt > DateTime.UtcNow)
        //    return (false, "A verification link was already sent. Check your inbox.");


        string token = Guid.NewGuid().ToString("N");
        string tokenHash = Helper.ComputeSha256Hash(token);
        user.EmailVerificationTokenHash = tokenHash;
        user.EmailVerificationTokenExpiresAt = DateTime.UtcNow.AddHours(24);

        if (!await _repo.UpdateUser(user))
        {
            return (false, "Failed to update verification token.");
        }

        try
        {
            await _emailService.SendVerificationEmail(normalized, token);
        }
        catch
        {
            return (false, "Failed to send verification email.");
        }

        // cooldown
        _cache.Set($"resend:{normalized}", true, TimeSpan.FromMinutes(1));

        return (true, "Verification link sent. Check your inbox.");
    }

    private static List<Claim> BuildClaims(int userId, int employeeId, int roleId, string roleName, DateTime? emailVerifiedAt)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim("employee_id", employeeId.ToString()),
            new Claim(ClaimTypes.Role, roleName),
            new Claim("role_id", roleId.ToString()),
        };
        // Only verified users carry the claim; unverified (null) get no claim.
        if (emailVerifiedAt.HasValue)
            claims.Add(new Claim("email_verified_at", emailVerifiedAt.Value.ToUniversalTime().ToString("o")));

        // Embed the effective permissions so tokens are self-describing.
        foreach (var permission in BusinessLayer.Authorization.RolePermissions.GetPermissions(roleName))
            claims.Add(new Claim("permission", permission));

        return claims;
    }
}
