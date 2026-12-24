using BusinessLayer.Authorization;
using BusinessLayer.DTOs.RepairOrderAmendments;
using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.RepairOrderServiceEmployeeAdditionalHours;
using BusinessLayer.Exceptions;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public sealed class RepairOrderAmendmentAdditionalHoursService
{
    private readonly RepairOrderAmendmentRepository _amendmentRepository;
    private readonly RepairOrderAmendmentAdditionalHoursRepository _repository;
    private readonly RepairOrderAmendmentServiceEmployeeWorkSessionsRepository _workSessionsRepository;
    private readonly VehicleRepairRepository _vehicleRepairRepository;
    private readonly GeneralSettingsService _generalSettingsService;
    private readonly ICurrentUser _currentUser;

    public RepairOrderAmendmentAdditionalHoursService(
        RepairOrderAmendmentRepository amendmentRepository,
        RepairOrderAmendmentAdditionalHoursRepository repository,
        RepairOrderAmendmentServiceEmployeeWorkSessionsRepository workSessionsRepository,
        VehicleRepairRepository vehicleRepairRepository,
        GeneralSettingsService generalSettingsService,
        ICurrentUser currentUser)
    {
        _amendmentRepository = amendmentRepository;
        _repository = repository;
        _workSessionsRepository = workSessionsRepository;
        _vehicleRepairRepository = vehicleRepairRepository;
        _generalSettingsService = generalSettingsService;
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

    public async Task<RepairOrderAmendmentResponse> CreateAsync(
        CreateRepairOrderAmendmentAdditionalHoursDTO request,
        int employeeId)
    {
        if (request.RequestedHours <= 0)
            return RepairOrderAmendmentResponse.InvalidAdditionalHoursStatus;

        var assignment = await _amendmentRepository.GetAssignmentAsync(request.AmendmentServiceEmployeeId);
        if (assignment is null)
            return RepairOrderAmendmentResponse.AssignmentNotFound;

        if (IsMechanic)
        {
            var currentEmployeeId = _currentUser.EmployeeId ?? throw new ForbiddenAccessException();
            if (assignment.EmployeeId != currentEmployeeId)
                throw new ForbiddenAccessException();
        }

        if (await _vehicleRepairRepository.IsCompletedAsync(assignment.AmendmentService.Amendment.RepairOrderId))
            return RepairOrderAmendmentResponse.VehicleRepairCompleted;

        var totalWorkingHours = await _workSessionsRepository.GetTotalWorkingHoursAsync(request.AmendmentServiceEmployeeId);
        if (assignment.AllocatedStandardLaborHours >= totalWorkingHours)
            return RepairOrderAmendmentResponse.AllocatedStandardLaborHoursExceeded;

        if (totalWorkingHours - assignment.AllocatedStandardLaborHours < request.RequestedHours)
            return RepairOrderAmendmentResponse.RequestedAdditionalHoursExceedActualExcessHours;

        var additionalHours = new RepairOrderAmendmentServiceEmployeeAdditionalHour
        {
            RepairOrderAmendmentServiceEmployeeId = request.AmendmentServiceEmployeeId,
            RequestedHours = decimal.Round(request.RequestedHours, 2),
            Reason = (byte)request.Reason,
            Status = (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Pending,
            CreatedById = employeeId,
            CreatedAt = DateTime.UtcNow
        };

        return await _repository.CreateAsync(additionalHours)
            ? RepairOrderAmendmentResponse.Success
            : RepairOrderAmendmentResponse.FailedToCreate;
    }

    public async Task<RepairOrderAmendmentResponse> ReviewAsync(
        ReviewRepairOrderAmendmentAdditionalHoursDTO request,
        int employeeId)
    {
        var additionalHours = await _repository.GetByIdAsync(request.RequestId);
        if (additionalHours is null)
            return RepairOrderAmendmentResponse.AdditionalHoursRequestNotFound;

        if (request.Status == RepairOrderServiceEmployeeAdditionalHourStatus.Pending)
            return RepairOrderAmendmentResponse.InvalidAdditionalHoursStatus;

        if (request.Status is RepairOrderServiceEmployeeAdditionalHourStatus.Approved
            or RepairOrderServiceEmployeeAdditionalHourStatus.PartiallyApproved)
        {
            if (!request.ApprovedHours.HasValue)
                return RepairOrderAmendmentResponse.ApprovedHoursRequired;
            if (request.ApprovedHours.Value < 0 || request.ApprovedHours.Value > additionalHours.RequestedHours)
                return RepairOrderAmendmentResponse.ApprovedHoursInvalid;
            if (request.Status == RepairOrderServiceEmployeeAdditionalHourStatus.PartiallyApproved &&
                request.ApprovedHours.Value >= additionalHours.RequestedHours)
                return RepairOrderAmendmentResponse.ApprovedHoursInvalid;
        }
        else if (request.ApprovedHours.HasValue &&
                 (request.ApprovedHours.Value < 0 || request.ApprovedHours.Value > additionalHours.RequestedHours))
        {
            return RepairOrderAmendmentResponse.ApprovedHoursInvalid;
        }

        additionalHours.Status = (byte)request.Status;
        additionalHours.Reason = (byte)request.Reason;
        additionalHours.ApprovedHours = request.ApprovedHours;
        additionalHours.ReviewedById = employeeId;
        additionalHours.ReviewedAt = DateTime.UtcNow;
        additionalHours.ReviewNotes = request.ReviewNotes;

        return await _repository.UpdateAsync(additionalHours)
            ? RepairOrderAmendmentResponse.Success
            : RepairOrderAmendmentResponse.Failed;
    }

    public async Task<(RepairOrderAmendmentResponse Response, List<RepairOrderAmendmentAdditionalHoursReadDTO> Items)> GetAsync(int assignmentId)
    {
        var assignment = await _amendmentRepository.GetAssignmentAsync(assignmentId);
        if (assignment is null)
            return (RepairOrderAmendmentResponse.AssignmentNotFound, new());

        if (IsMechanic)
        {
            var currentEmployeeId = _currentUser.EmployeeId ?? throw new ForbiddenAccessException();
            if (assignment.EmployeeId != currentEmployeeId)
                throw new ForbiddenAccessException();
        }

        var requests = await _repository.GetByAssignmentAsync(assignmentId);
        var result = new List<RepairOrderAmendmentAdditionalHoursReadDTO>(requests.Count);
        foreach (var request in requests)
        {
            result.Add(new RepairOrderAmendmentAdditionalHoursReadDTO
            {
                Id = request.Id,
                AmendmentServiceEmployeeId = request.RepairOrderAmendmentServiceEmployeeId,
                RequestedHours = request.RequestedHours,
                ApprovedHours = request.ApprovedHours,
                Reason = (RepairOrderServiceEmployeeAdditionalHourReason)request.Reason,
                Status = (RepairOrderServiceEmployeeAdditionalHourStatus)request.Status,
                CreatedById = request.CreatedById,
                ReviewedById = request.ReviewedById,
                ReviewNotes = request.ReviewNotes,
                CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(request.CreatedAt),
                ReviewedAt = request.ReviewedAt.HasValue
                    ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(request.ReviewedAt.Value)
                    : null
            });
        }

        return (RepairOrderAmendmentResponse.Success, result);
    }

    public async Task<PagedResponseDTO<RepairOrderAmendmentAdditionalHoursListDTO>> GetRequestsAsync(
        RepairOrderServiceEmployeeAdditionalHoursQueryDTO query)
    {
        var (requests, totalCount) = await _repository.GetRequestsAsync(
            query.SearchTerm,
            query.Status.HasValue ? (byte?)query.Status.Value : null,
            query.DateFrom?.Date,
            query.DateTo?.Date.AddDays(1),
            query.Page,
            query.PageSize,
            MechanicScopeEmployeeId);

        var data = new List<RepairOrderAmendmentAdditionalHoursListDTO>();
        foreach (var request in requests)
        {
            data.Add(new RepairOrderAmendmentAdditionalHoursListDTO
            {
            Id = request.Id,
            EmployeeName = request.EmployeeName,
            RepairOrderNumber = request.RepairOrderNumber,
            VehicleCompany = request.VehicleCompany,
            VehicleModel = request.VehicleModel,
            PlateNumber = request.PlateNumber,
            ServiceName = request.ServiceName,
            AllocatedHours = request.AllocatedHours,
            ActualWorkingHours = TimeSpan.FromSeconds(request.ActualWorkingSeconds),
            RequestedHours = request.RequestedHours,
            ApprovedHours = request.ApprovedHours,
            Reason = (RepairOrderServiceEmployeeAdditionalHourReason)request.Reason,
            Status = (RepairOrderServiceEmployeeAdditionalHourStatus)request.Status,
            RequestedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(request.RequestedAt)
            });
        }

        return new PagedResponseDTO<RepairOrderAmendmentAdditionalHoursListDTO>
        {
            Data = data,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<RepairOrderServiceEmployeeAdditionalHoursStatisticsDTO> GetStatisticsAsync()
    {
        var (pendingRequests, approvedRequests, partiallyApprovedRequests, rejectedRequests, approvedAdditionalHours) =
            await _repository.GetStatisticsAsync(MechanicScopeEmployeeId);

        return new RepairOrderServiceEmployeeAdditionalHoursStatisticsDTO
        {
            PendingRequests = pendingRequests,
            ApprovedRequests = approvedRequests,
            PartiallyApprovedRequests = partiallyApprovedRequests,
            RejectedRequests = rejectedRequests,
            ApprovedAdditionalHours = approvedAdditionalHours
        };
    }
}
