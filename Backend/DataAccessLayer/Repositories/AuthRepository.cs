using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

// Kitchen: the ONLY place that uses _context.
// Simple version: no interface, no CancellationToken.
public class AuthRepository
{
    private readonly AppDbContext _context;

    public AuthRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> EmailExists(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<int> GetRoleId(string roleName)
    {
        var role = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Name == roleName);
        if (role == null) return 0;
        return role.Id;
    }

    public async Task<(int RoleId, string? RoleName)> GetRoleByUserId(int userId)
    {
        var employee = await _context.Employees.AsNoTracking()
            .Include(e => e.Role)
            .FirstOrDefaultAsync(e => e.UserId == userId);
        return employee == null ? (0, null) : (employee.RoleId, employee.Role?.Name);
    }

    public async Task<int?> GetEmployeeIdByUserId(int userId)
    {
        return await _context.Employees
            .AsNoTracking()
            .Where(e => e.UserId == userId)
            .Select(e => (int?)e.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<List<(int Id, string Name)>> GetAllRolesAsync()
    {
        var roles = await _context.Roles.AsNoTracking().Select(r => new { r.Id, r.Name }).ToListAsync();
        return roles.Select(r => (r.Id, r.Name)).ToList();
    }

    public async Task<int> Register(Person person, User user)
    {
        user.Person = person;
        _context.Users.Add(user);
        return await _context.SaveChangesAsync();
    }

    public async Task<int?> AddEmployee(int userId, int roleId)
    {
        if (!await _context.Users.AnyAsync(u => u.Id == userId) ||
            await _context.Employees.AnyAsync(e => e.UserId == userId))
        {
            return null;
        }

        var employee = new Employee
        {
            UserId = userId,
            RoleId = roleId,
            IsActive = true
        };

        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();
        return employee.Id;
    }

    public async Task CreateRefreshToken(int userId, string tokenHash, DateTime expiresAt, string ip = "server", string? deviceName = null)
    {
        var next = new RefreshToken
        {
            UserId = userId,
            TokenHash = tokenHash,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt,
            CreatedByIp = ip,
            DeviceName = deviceName
        };
        _context.RefreshTokens.Add(next);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    // Refresh flow: rotate ONE token chain. Returns UserId, or null if invalid/reused/expired.
    public async Task<int?> RotateRefreshToken(string oldTokenHash, string newTokenHash, DateTime expiresAt,
        byte revokedReason, string ip = "server")
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var now = DateTime.UtcNow;

            var old = await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.TokenHash == oldTokenHash);

            if (old == null || old.RevokedAt != null || old.ExpiresAt <= now)
                return null;

            var next = new RefreshToken
            {
                UserId = old.UserId,
                TokenHash = newTokenHash,
                CreatedAt = now,
                ExpiresAt = expiresAt,
                CreatedByIp = ip,
                DeviceName = old.DeviceName
            };

            _context.RefreshTokens.Add(next);
            await _context.SaveChangesAsync(); // get next.Id first

            old.RevokedAt = now;
            old.RevokedByIp = ip;
            old.RevokedReason = revokedReason;
            old.ReplacedByTokenId = next.Id;
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return old.UserId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // Logout one device / logout everywhere.
    public async Task RevokeRefreshToken(string tokenHash, byte revokedReason, string ip = "server")
    {
        var row = await _context.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash && t.RevokedAt == null);
        if (row == null) return ;
        row.RevokedAt = DateTime.UtcNow;
        row.RevokedByIp = ip;
        row.RevokedReason = revokedReason;
        await _context.SaveChangesAsync();
    }

    public async Task RevokeAllRefreshTokens(int userId, byte revokedReason, string ip = "server")
    {
        var active = await _context.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync();
        var now = DateTime.UtcNow;
        foreach (var t in active)
        {
            t.RevokedAt = now;
            t.RevokedByIp = ip;
            t.RevokedReason = revokedReason;
        }
        await _context.SaveChangesAsync();
    }

    // Latest still-valid token, or null.
    public async Task<(string token, DateTime expires)?> GetRefreshToken(int userId)
    {
        var row = await _context.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null && t.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync();
        if (row == null) return null;
        return (row.TokenHash, row.ExpiresAt);
    }

    public async Task<User?> GetUserByTokenHash(string tokenHash)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.EmailVerificationTokenHash == tokenHash);
    }

    public async Task ClearEmailVerificationToken(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            user.EmailVerificationTokenHash = null;
            user.EmailVerificationTokenExpiresAt = null;
            user.EmailVerifiedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<User?> GetUserById(int id)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<bool> UpdateUser(User user)
    {
        _context.Users.Update(user);

        _context.Entry(user).Property(u => u.Email).IsModified = true;
        _context.Entry(user).Property(u => u.EmailVerifiedAt).IsModified = true;
        _context.Entry(user).Property(u => u.EmailVerificationTokenHash).IsModified = true;
        _context.Entry(user).Property(u => u.EmailVerificationTokenExpiresAt).IsModified = true;

        return await _context.SaveChangesAsync() > 0;
    }

    // Mark only the password reset token fields as modified without saving so callers can
    // include this change in a surrounding transaction and call SaveChangesAsync once.
    public Task UpdateUserPasswordReset(int userId, string? tokenHash, DateTime? expiresAt)
    {
        var user = new User { Id = userId };
        _context.Users.Attach(user);
        user.PasswordResetTokenHash = tokenHash;
        user.PasswordResetTokenExpiresAt = expiresAt;
        _context.Entry(user).Property(u => u.PasswordResetTokenHash).IsModified = true;
        _context.Entry(user).Property(u => u.PasswordResetTokenExpiresAt).IsModified = true;
        return Task.CompletedTask;
    }

    public async Task<(int Id, string PasswordHash, int RoleId, string RoleName, DateTime? EmailVerifiedAt)> GetUserByEmail(string email)
    {
        return await _context.Users.AsNoTracking().Where(u => u.Email == email).Select(u =>
                (ValueTuple<int, string, int, string, DateTime?>?)new ValueTuple<int, string, int, string, DateTime?>(u.Id, u.PasswordHash, u.Employee == null ? 0 : u.Employee.RoleId, u.Employee == null ? string.Empty : u.Employee.Role.Name, u.EmailVerifiedAt))
                    .FirstOrDefaultAsync() ?? (0, string.Empty, 0, string.Empty, null);
    }

    public async Task<User?> GetUserByEmailForPasswordReset(string email)
    {
        // Project only the required columns into a User instance to avoid selecting all columns.
        return await _context.Users
            .Where(u => u.Email == email)
            .Select(u => new User
            {
                Id = u.Id,
                PasswordResetTokenHash = u.PasswordResetTokenHash,
                PasswordResetTokenExpiresAt = u.PasswordResetTokenExpiresAt
            })
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public async Task<RefreshToken?> GetOldRefreshToken(string tokenHash)
    {
        return await _context.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash);
    }

    public async Task<User?> GetUserByPasswordResetTokenHash(string tokenHash)
    {
        return await _context.Users
            .Where(u => u.PasswordResetTokenHash == tokenHash)
            .Select(u => new User
            {
                Id = u.Id,
                PasswordResetTokenHash = u.PasswordResetTokenHash,
                PasswordResetTokenExpiresAt = u.PasswordResetTokenExpiresAt
            })
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    // Stage updating the password and clearing the reset token fields without saving.
    public Task UpdateUserPasswordAndClearReset(int userId, string newPasswordHash)
    {
        var user = new User { Id = userId };
        _context.Users.Attach(user);
        user.PasswordHash = newPasswordHash;
        user.PasswordResetTokenHash = null;
        user.PasswordResetTokenExpiresAt = null;
        _context.Entry(user).Property(u => u.PasswordHash).IsModified = true;
        _context.Entry(user).Property(u => u.PasswordResetTokenHash).IsModified = true;
        _context.Entry(user).Property(u => u.PasswordResetTokenExpiresAt).IsModified = true;
        return Task.CompletedTask;
    }

}
