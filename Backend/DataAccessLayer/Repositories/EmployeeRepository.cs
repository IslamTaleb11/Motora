using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using System.Linq;

namespace DataAccessLayer.Repositories;

public class EmployeeRepository
{
    private readonly AppDbContext _db;

    public EmployeeRepository(AppDbContext db)
    {
        _db = db;
    }

    private IQueryable<EmployeeListModel> BuildProjection()
    {
        return _db.Employees.AsNoTracking().Select(employee => new EmployeeListModel
        {
            EmployeeId = employee.Id,
            UserId = employee.UserId,
            FirstName = employee.User.Person.FirstName,
            LastName = employee.User.Person.LastName,
            Email = employee.User.Email,
            Phone = employee.User.Person.Phone,
            RoleId = employee.RoleId,
            RoleName = employee.Role.Name,
            IsActive = employee.IsActive,
            CompensationType = employee.EmployeeCompensations
                .OrderByDescending(compensation => compensation.Id)
                .Select(compensation => (byte?)compensation.CompensationType)
                .FirstOrDefault(),
            CompensationAmount = employee.EmployeeCompensations
                .OrderByDescending(compensation => compensation.Id)
                .Select(compensation => (decimal?)compensation.Amount)
                .FirstOrDefault(),
            CompensationRowVersion = employee.EmployeeCompensations
                .OrderByDescending(compensation => compensation.Id)
                .Select(compensation => compensation.RowVersion)
                .FirstOrDefault()
        });

    }

    public async Task<(List<EmployeeListModel> Items, int TotalCount, int ActiveCount, int InactiveCount)> GetManagementPageAsync(EmployeeFilterRequestModel request, int? scopedEmployeeId = null)
    {
        var query = BuildProjection();
        if (scopedEmployeeId.HasValue)
        {
            var employeeId = scopedEmployeeId.Value;
            query = query.Where(employee => employee.EmployeeId == employeeId);
        }
        query = ApplyFilters(query, request);

        var totalCount = await query.CountAsync();
        var activeCount = await query.CountAsync(employee => employee.IsActive);
        var inactiveCount = totalCount - activeCount;
        var items = await query.OrderBy(employee => employee.EmployeeId)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return (items, totalCount, activeCount, inactiveCount);
    }

    private static IQueryable<EmployeeListModel> ApplyFilters(IQueryable<EmployeeListModel> query, EmployeeFilterRequestModel request)
    {
        if (request.Status == EmployeeFilterEnum.EmployeeFilter.Active)
            query = query.Where(employee => employee.IsActive);
        else if (request.Status == EmployeeFilterEnum.EmployeeFilter.Inactive)
            query = query.Where(employee => !employee.IsActive);

        if (request.RoleId.HasValue)
            query = query.Where(employee => employee.RoleId == request.RoleId.Value);

        if (request.CompensationType.HasValue)
            query = query.Where(employee => employee.CompensationType == (byte)request.CompensationType.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(employee =>
                (employee.FirstName + " " + employee.LastName).Contains(search) ||
                employee.Email.Contains(search) ||
                employee.Phone.Contains(search));
        }

        return query;
    }

    public Task<EmployeeListModel?> GetManagementByIdAsync(int id)
    {
        return BuildProjection().FirstOrDefaultAsync(employee => employee.EmployeeId == id);
    }

    public async Task<EmployeeOperationResult> CreateCompensationAsync(EmployeeCompensationCreateModel model)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            if (!await _db.Employees.AnyAsync(employee => employee.Id == model.EmployeeId))
                return EmployeeOperationResult.NotFound;
            if (await _db.EmployeeCompensations.AnyAsync(compensation => compensation.EmployeeId == model.EmployeeId))
                return EmployeeOperationResult.CompensationAlreadyExists;

            await _db.EmployeeCompensations.AddAsync(new EmployeeCompensation
            {
                EmployeeId = model.EmployeeId,
                CompensationType = model.CompensationType,
                Amount = model.Amount,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return EmployeeOperationResult.Success;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<EmployeeOperationResult> UpdateManagementAsync(int id, EmployeeUpdateModel model)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var employee = await _db.Employees.FirstOrDefaultAsync(item => item.Id == id);
            if (employee is null)
                return EmployeeOperationResult.NotFound;
            if (!await _db.Roles.AnyAsync(role => role.Id == model.RoleId && role.Id != (int)RoleEnum.Pending))
                return EmployeeOperationResult.RoleNotFound;

            var compensation = await _db.EmployeeCompensations
                .Where(item => item.EmployeeId == id)
                .OrderByDescending(item => item.Id)
                .FirstOrDefaultAsync();
            if (compensation is null)
                return EmployeeOperationResult.InvalidCompensation;
            if (!compensation.RowVersion.SequenceEqual(model.RowVersion))
                return EmployeeOperationResult.ConcurrencyConflict;

            employee.RoleId = model.RoleId;
            compensation.CompensationType = model.CompensationType;
            compensation.Amount = model.Amount;
            compensation.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return EmployeeOperationResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            return EmployeeOperationResult.ConcurrencyConflict;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<EmployeeOperationResult> SetActiveAsync(int id, bool isActive)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(item => item.Id == id);
        if (employee is null)
            return EmployeeOperationResult.NotFound;
        employee.IsActive = isActive;
        await _db.SaveChangesAsync();
        return EmployeeOperationResult.Success;
    }

    public async Task<int> CreateAsync(Employee employee)
    {
        await _db.Employees.AddAsync(employee);
        await _db.SaveChangesAsync();
        return employee.Id;
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _db.Employees
            .Include(e => e.User)
            .ThenInclude(u => u.Person)
            .Include(e => e.Role)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Employee?> GetByUserIdAsync(int userId)
    {
        return await _db.Employees
            .Include(e => e.User)
            .ThenInclude(u => u.Person)
            .Include(e => e.Role)
            .FirstOrDefaultAsync(e => e.UserId == userId);
    }

    public async Task<(List<Employee>, int)> GetPagedAsync(int page, int pageSize, Shared.Enums.EmployeeFilterEnum.EmployeeFilter filter)
    {
        var query = _db.Employees
            .AsNoTracking()
            .Include(e => e.User)
            .ThenInclude(u => u.Person)
            .Include(e => e.Role)
            .AsQueryable();
        if (filter == Shared.Enums.EmployeeFilterEnum.EmployeeFilter.Active)
        {
            query = query.Where(e => e.IsActive);
        }
        else if (filter == Shared.Enums.EmployeeFilterEnum.EmployeeFilter.Inactive)
        {
            query = query.Where(e => !e.IsActive);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<(int total, int active, int inactive)> GetCountsAsync()
    {
        var total = await _db.Employees.CountAsync();
        var active = await _db.Employees.CountAsync(e => e.IsActive);
        var inactive = await _db.Employees.CountAsync(e => !e.IsActive);
        return (total, active, inactive);
    }

    public async Task<(int Total, int Active, int Inactive)> GetTableCountsAsync(string? searchTerm, int? roleId)
    {
        IQueryable<Employee> query = _db.Employees.AsNoTracking().Include(e => e.User).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var qLower = searchTerm.ToLower();
            query = query.Where(e => ((e.User.Person.FirstName ?? string.Empty) + " " + (e.User.Person.LastName ?? string.Empty)).ToLower().Contains(qLower)
                || (e.User.Email ?? string.Empty).ToLower().Contains(qLower));
        }

        if (roleId.HasValue && roleId.Value > 0)
        {
            query = query.Where(e => e.RoleId == roleId.Value);
        }

        var total = await query.CountAsync();
        var active = await query.CountAsync(e => e.IsActive);
        var inactive = total - active;
        return (total, active, inactive);
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _db.Employees.CountAsync();
    }

    public async Task<int> CountActiveAsync()
    {
        return await _db.Employees.CountAsync(e => e.IsActive);
    }

    public async Task<(int total, int active, int inactive)> GetCountsAsyncForSearch(string? searchTerm)
    {
        var query = _db.Employees.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var qLower = searchTerm.ToLower();
            query = query.Where(e =>
                ((e.User.Person.FirstName ?? string.Empty) + " " + (e.User.Person.LastName ?? string.Empty)).ToLower().Contains(qLower) ||
                (e.User.Email ?? string.Empty).ToLower().Contains(qLower)
            );
        }

        var total = await query.CountAsync();
        var active = await query.CountAsync(e => e.IsActive);
        var inactive = await query.CountAsync(e => !e.IsActive);

        return (total, active, inactive);
    }

    public async Task<(List<Employee>, int)> SearchPagedAsync(string? search, int page, int pageSize, Shared.Enums.EmployeeFilterEnum.EmployeeFilter filter)
    {
        var query = _db.Employees
            .AsNoTracking()
            .Include(e => e.User)
            .ThenInclude(u => u.Person)
            .Include(e => e.Role)
            .AsQueryable();

        if (filter == Shared.Enums.EmployeeFilterEnum.EmployeeFilter.Active)
        {
            query = query.Where(e => e.IsActive);
        }
        else if (filter == Shared.Enums.EmployeeFilterEnum.EmployeeFilter.Inactive)
        {
            query = query.Where(e => !e.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(e =>
                (e.User.Person.FirstName + " " + e.User.Person.LastName).ToLower().Contains(searchLower) ||
                e.User.Email.ToLower().Contains(searchLower)
            );
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<bool> UpdateAsync(Employee employee)
    {
        _db.Employees.Update(employee);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<bool> ExistsByUserIdAsync(int userId)
    {
        return await _db.Employees.AnyAsync(e => e.UserId == userId);
    }

    public async Task<bool> UserExistsAsync(int userId)
    {
        return await _db.Users.AnyAsync(u => u.Id == userId);
    }

    public async Task<bool> EmployeeExistsAsync(int employeeId)
    {
        return await _db.Employees.AnyAsync(e => e.Id == employeeId);
    }

    public async Task<string?> GetRoleByEmployeeId(int employeeId)
    {
        var employee = await _db.Employees.Include(e => e.Role).FirstOrDefaultAsync(e => e.Id == employeeId);
        return employee?.Role?.Name ?? string.Empty;
    }

    public Task<bool> RoleExistsAsync(int roleId)
    {
        return _db.Roles.AnyAsync(role => role.Id == roleId);
    }
}
