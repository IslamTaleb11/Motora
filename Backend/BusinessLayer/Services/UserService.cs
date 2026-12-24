using BusinessLayer.DTOs.Users;
using BusinessLayer.Enums;
using DataAccessLayer.Repositories;
using Microsoft.Extensions.Logging;

namespace BusinessLayer.Services;

public sealed class UserService
{
    private readonly UserRepository _repository;
    private readonly AuthRepository _authRepository;
    private readonly EmployeeRepository _employeeRepository;
    private readonly AuthService _authService;
    private readonly ILogger<UserService> _logger;

    public UserService(
        UserRepository repository,
        AuthRepository authRepository,
        EmployeeRepository employeeRepository,
        AuthService authService,
        ILogger<UserService> logger)
    {
        _repository = repository;
        _authRepository = authRepository;
        _employeeRepository = employeeRepository;
        _authService = authService;
        _logger = logger;
    }

    public async Task<UserPagedResponseDTO> GetPagedAsync(UserQueryDTO query)
    {
        var (items, totalCount) = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.Search);

        return new UserPagedResponseDTO
        {
            Items = items.Select(user => new UserListDTO
            {
                UserId = user.UserId,
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsEmailVerified = user.EmailVerifiedAt.HasValue,
                IsEmployee = user.IsEmployee
            }).ToList(),
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<CurrentUserDTO?> GetCurrentUserAsync(int userId)
    {
        var employee = await _employeeRepository.GetByUserIdAsync(userId);
        if (employee is null)
            return null;

        var roleName = employee.Role?.Name ?? string.Empty;
        return new CurrentUserDTO
        {
            UserId = employee.User.Id,
            EmployeeId = employee.Id,
            RoleId = employee.RoleId,
            FirstName = employee.User.Person.FirstName,
            LastName = employee.User.Person.LastName,
            Email = employee.User.Email,
            Role = roleName,
            IsActive = employee.IsActive,
            Permissions = BusinessLayer.Authorization.RolePermissions.GetPermissions(roleName).ToArray()
        };
    }

    public async Task<UserProfileUpdateError> UpdateProfileAsync(int userId, UserProfileUpdateDTO dto)
    {
        var employee = await _employeeRepository.GetByUserIdAsync(userId);
        if (employee is null)
            return UserProfileUpdateError.UserNotFound;

        if (!employee.IsActive)
            return UserProfileUpdateError.UserInactive;

        var email = dto.Email.Trim();
        if (!string.Equals(employee.User.Email, email, StringComparison.OrdinalIgnoreCase) &&
            await _authRepository.EmailExists(email))
        {
            return UserProfileUpdateError.EmailAlreadyExists;
        }

        var oldEmail = employee.User.Email;
        var oldFirstName = employee.User.Person.FirstName;
        var oldLastName = employee.User.Person.LastName;
        var oldTokenHash = employee.User.EmailVerificationTokenHash;
        var oldEmailVerifiedAt = employee.User.EmailVerifiedAt;
        var oldTokenExpiresAt = employee.User.EmailVerificationTokenExpiresAt;
        var emailChanged = !string.Equals(oldEmail, email, StringComparison.OrdinalIgnoreCase);

        employee.User.Email = email;
        employee.User.Person.FirstName = dto.FirstName.Trim();
        employee.User.Person.LastName = dto.LastName.Trim();

        string? token = null;
        if (emailChanged)
        {
            token = Guid.NewGuid().ToString("N");
            employee.User.EmailVerificationTokenHash = Helper.ComputeSha256Hash(token);
            employee.User.EmailVerifiedAt = null;
            employee.User.EmailVerificationTokenExpiresAt = DateTime.UtcNow.AddHours(24);
        }

        try
        {
            if (!await _authRepository.UpdateUser(employee.User))
            {
                employee.User.Email = oldEmail;
                employee.User.Person.FirstName = oldFirstName;
                employee.User.Person.LastName = oldLastName;
                employee.User.EmailVerificationTokenHash = oldTokenHash;
                employee.User.EmailVerifiedAt = oldEmailVerifiedAt;
                employee.User.EmailVerificationTokenExpiresAt = oldTokenExpiresAt;
                return UserProfileUpdateError.UpdateFailed;
            }
        }
        catch (Exception ex)
        {
            employee.User.Email = oldEmail;
            employee.User.Person.FirstName = oldFirstName;
            employee.User.Person.LastName = oldLastName;
            employee.User.EmailVerificationTokenHash = oldTokenHash;
            employee.User.EmailVerifiedAt = oldEmailVerifiedAt;
            employee.User.EmailVerificationTokenExpiresAt = oldTokenExpiresAt;

            _logger.LogError(ex, "Failed to save profile update for user {UserId}", userId);
            return UserProfileUpdateError.UpdateFailed;
        }

        if (emailChanged)
        {
            try
            {
                await _authService.PrepareAndSendVerificationEmailAsync(
                    email,
                    employee.User.Person.FirstName,
                    employee.User.Person.LastName,
                    token!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send verification email to {Email}", email);
                return UserProfileUpdateError.VerificationEmailSendFailed;
            }
        }

        return UserProfileUpdateError.None;
    }

    public async Task<UserPasswordUpdateError> UpdatePasswordAsync(int userId, UserPasswordUpdateDTO dto)
    {
        var employee = await _employeeRepository.GetByUserIdAsync(userId);
        if (employee is null)
            return UserPasswordUpdateError.UserNotFound;

        if (!employee.IsActive)
            return UserPasswordUpdateError.UserInactive;

        if (!PasswordHasher.Verify(dto.OldPassword, employee.User.PasswordHash))
            return UserPasswordUpdateError.IncorrectOldPassword;

        await _authRepository.UpdateUserPasswordAndClearReset(
            userId,
            PasswordHasher.Hash(dto.NewPassword));
        await _authRepository.SaveChangesAsync();

        return UserPasswordUpdateError.None;
    }
}
