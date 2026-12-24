using BusinessLayer.Authorization;
using BusinessLayer.DTOs.RepairOrderAmendments;
using BusinessLayer.Exceptions;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public sealed class RepairOrderAmendmentWorkSessionsService
{
    private readonly RepairOrderAmendmentRepository _amendmentRepository;
    private readonly RepairOrderAmendmentServiceEmployeeWorkSessionsRepository _sessionRepository;
    private readonly VehicleRepairRepository _vehicleRepairRepository;
    private readonly GeneralSettingsService _generalSettingsService;
    private readonly ICurrentUser _currentUser;

    public RepairOrderAmendmentWorkSessionsService(
        RepairOrderAmendmentRepository amendmentRepository,
        RepairOrderAmendmentServiceEmployeeWorkSessionsRepository sessionRepository,
        VehicleRepairRepository vehicleRepairRepository,
        GeneralSettingsService generalSettingsService,
        ICurrentUser currentUser)
    {
        _amendmentRepository = amendmentRepository;
        _sessionRepository = sessionRepository;
        _vehicleRepairRepository = vehicleRepairRepository;
        _generalSettingsService = generalSettingsService;
        _currentUser = currentUser;
    }

    private bool IsMechanic => _currentUser.HasRole("Mechanic");

    private void EnsureAssignmentOwnership(int assignmentEmployeeId)
    {
        if (!IsMechanic)
            return;
        var employeeId = _currentUser.EmployeeId ?? throw new ForbiddenAccessException();
        if (assignmentEmployeeId != employeeId)
            throw new ForbiddenAccessException();
    }

    public async Task<RepairOrderAmendmentResponse> ToggleAsync(
        RepairOrderAmendmentServiceEmployeeWorkSessionDTO request,
        int employeeId)
    {
        if (!Enum.IsDefined(request.WorkStatus))
            return RepairOrderAmendmentResponse.InvalidStatus;

        var assignment = await _amendmentRepository.GetAssignmentAsync(request.AmendmentServiceEmployeeId);
        if (assignment is null)
            return RepairOrderAmendmentResponse.AssignmentNotFound;

        EnsureAssignmentOwnership(assignment.EmployeeId);

        if (await _vehicleRepairRepository.IsCompletedAsync(assignment.AmendmentService.Amendment.RepairOrderId))
            return RepairOrderAmendmentResponse.VehicleRepairCompleted;

        if (assignment.WorkStatus == (byte)RepairOrderServiceEmployeeWorkStatus.Completed)
            return RepairOrderAmendmentResponse.AssignmentCompleted;

        try
        {
            var toggled = await _sessionRepository.ToggleAsync(
                assignment,
                employeeId,
                (byte)request.WorkStatus);

            return toggled
                ? RepairOrderAmendmentResponse.Success
                : RepairOrderAmendmentResponse.WorkSessionConflict;
        }
        catch (InvalidOperationException)
        {
            return RepairOrderAmendmentResponse.WorkSessionConflict;
        }
        catch
        {
            return RepairOrderAmendmentResponse.Failed;
        }
    }

    public async Task<(RepairOrderAmendmentResponse Response, List<RepairOrderAmendmentServiceEmployeeWorkSessionReadDTO> Sessions)> GetAsync(int assignmentId)
    {
        var assignment = await _amendmentRepository.GetAssignmentAsync(assignmentId);
        if (assignment is null)
            return (RepairOrderAmendmentResponse.AssignmentNotFound, new());

        EnsureAssignmentOwnership(assignment.EmployeeId);

        var sessions = await _sessionRepository.GetByAssignmentAsync(assignmentId);
        var now = DateTime.UtcNow;

        var dtos = new List<RepairOrderAmendmentServiceEmployeeWorkSessionReadDTO>();
        foreach (var session in sessions)
        {
            var startedAt = DateTime.SpecifyKind(session.StartedAt, DateTimeKind.Utc);
            DateTime? endedAt = session.EndedAt.HasValue
                ? DateTime.SpecifyKind(session.EndedAt.Value, DateTimeKind.Utc)
                : null;

            dtos.Add(new RepairOrderAmendmentServiceEmployeeWorkSessionReadDTO
            {
                Id = session.Id,
                RepairOrderAmendmentServiceEmployeeId = session.RepairOrderAmendmentServiceEmployeeId,
                StartedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(startedAt),
                EndedAt = endedAt.HasValue
                    ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(endedAt.Value)
                    : null,
                ElapsedSeconds = Math.Max(0L, (long)((endedAt ?? now) - startedAt).TotalSeconds),
                StartedById = session.StartedById,
                EndedById = session.EndedById,
                CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(
                    DateTime.SpecifyKind(session.CreatedAt, DateTimeKind.Utc))
            });
        }

        return (RepairOrderAmendmentResponse.Success, dtos);
    }
}
