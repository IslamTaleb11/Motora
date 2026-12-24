using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Employees;
using BusinessLayer.Exceptions;
using BusinessLayer.Models;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public class EmployeeService
{
    private readonly EmployeeRepository _repo;
    private readonly ICurrentUser _currentUser;

    public EmployeeService(EmployeeRepository repo, ICurrentUser currentUser)
    {
        _repo = repo;
        _currentUser = currentUser;
    }

    private bool IsMechanic => _currentUser.HasRole("Mechanic");

    private int? MechanicScopeEmployeeId
    {
        get
        {
            if (!IsMechanic)
                return null;
            return _currentUser.EmployeeId ?? throw new ForbiddenAccessException();
        }
    }

    public async Task<EmployeeOperationResultModel> CreateManagementAsync(CreateEmployeeRequest request)
    {
        var validation = ValidateCompensation(request.Compensation);
        if (validation != EmployeeOperationResult.Success)
            return new() { Result = validation };

        var result = await _repo.CreateCompensationAsync(new EmployeeCompensationCreateModel
        {
            EmployeeId = request.EmployeeId,
            CompensationType = (byte)request.Compensation.CompensationType,
            Amount = request.Compensation.Amount
        });

        return new() { Result = result, EmployeeId = request.EmployeeId };
    }

    public async Task<EmployeePageResultModel> GetManagementPageAsync(EmployeeFilterRequest request)
    {
        var (items, totalCount, activeCount, inactiveCount) = await _repo.GetManagementPageAsync(new EmployeeFilterRequestModel
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            Search = request.Search,
            Status = request.Status,
            RoleId = request.RoleId,
            CompensationType = request.CompensationType
        }, MechanicScopeEmployeeId);

        return new EmployeePageResultModel
        {
            Items = items.Select(MapList).ToList(),
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            ActiveCount = activeCount,
            InactiveCount = inactiveCount
        };
    }

    public async Task<EmployeeDetailsResponse?> GetManagementByIdAsync(int id)
    {
        if (IsMechanic)
        {
            var employeeId = _currentUser.EmployeeId ?? throw new ForbiddenAccessException();
            if (id != employeeId)
                throw new ForbiddenAccessException();
        }

        var employee = await _repo.GetManagementByIdAsync(id);
        return employee is null ? null : MapDetails(employee);
    }

    public async Task<EmployeeOperationResultModel> UpdateManagementAsync(int id, UpdateEmployeeRequest request)
    {
        var validation = ValidateCompensation(request.Compensation);
        if (validation != EmployeeOperationResult.Success)
            return new() { Result = validation };

        var result = await _repo.UpdateManagementAsync(id, new EmployeeUpdateModel
        {
            RoleId = request.RoleId,
            CompensationType = (byte)request.Compensation.CompensationType,
            Amount = request.Compensation.Amount,
            RowVersion = request.RowVersion
        });

        return new() { Result = result };
    }

    public Task<EmployeeOperationResult> ActivateAsync(int id) => _repo.SetActiveAsync(id, true);

    public Task<EmployeeOperationResult> DeactivateAsync(int id) => _repo.SetActiveAsync(id, false);

    private static EmployeeOperationResult ValidateCompensation(EmployeeCompensationDTO? compensation)
    {
        if (compensation is null || !Enum.IsDefined(compensation.CompensationType) || compensation.Amount <= 0)
            return EmployeeOperationResult.InvalidCompensation;
        return EmployeeOperationResult.Success;
    }

    private static EmployeeListResponse MapList(EmployeeListModel model)
    {
        return new EmployeeListResponse
        {
            EmployeeId = model.EmployeeId,
            UserId = model.UserId,
            FullName = $"{model.FirstName} {model.LastName}".Trim(),
            Email = model.Email,
            PhoneNumber = model.Phone,
            RoleId = model.RoleId,
            RoleName = model.RoleName,
            IsActive = model.IsActive,
            Compensation = model.CompensationType.HasValue
                ? new EmployeeCompensationResponse
                {
                    CompensationType = (CompensationType)model.CompensationType.Value,
                    Amount = model.CompensationAmount ?? 0
                }
                : null,
            CompensationRowVersion = model.CompensationRowVersion
        };
    }

    private static EmployeeDetailsResponse MapDetails(EmployeeListModel model)
    {
        var result = MapList(model);
        return new EmployeeDetailsResponse
        {
            EmployeeId = result.EmployeeId,
            UserId = result.UserId,
            FullName = result.FullName,
            Email = result.Email,
            PhoneNumber = result.PhoneNumber,
            RoleId = result.RoleId,
            RoleName = result.RoleName,
            IsActive = result.IsActive,
            CompensationRowVersion = result.CompensationRowVersion,
            Compensation = result.Compensation
        };
    }

    public async Task<int?> GetEmployeeIdByUserIdAsync(int userId)
    {
        return (await _repo.GetByUserIdAsync(userId))?.Id;
    }

    public Task<bool> EmployeeExistsAsync(int employeeId) => _repo.EmployeeExistsAsync(employeeId);

    public Task<string?> GetRoleByEmployeeIdAsync(int employeeId) => _repo.GetRoleByEmployeeId(employeeId);
}
