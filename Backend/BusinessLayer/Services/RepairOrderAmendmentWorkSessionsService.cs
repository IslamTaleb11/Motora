using BusinessLayer.DTOs.RepairOrderAmendments;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public sealed class RepairOrderAmendmentWorkSessionsService
{
    private readonly RepairOrderAmendmentRepository _amendmentRepository;
    private readonly RepairOrderAmendmentServiceEmployeeWorkSessionsRepository _sessionRepository;
    private readonly VehicleRepairRepository _vehicleRepairRepository;
    private readonly GeneralSettingsService _generalSettingsService;

    public RepairOrderAmendmentWorkSessionsService(
        RepairOrderAmendmentRepository amendmentRepository,
        RepairOrderAmendmentServiceEmployeeWorkSessionsRepository sessionRepository,
        VehicleRepairRepository vehicleRepairRepository,
        GeneralSettingsService generalSettingsService)
    {
        _amendmentRepository = amendmentRepository;
        _sessionRepository = sessionRepository;
        _vehicleRepairRepository = vehicleRepairRepository;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<RepairOrderAmendmentResponse> ToggleAsync(
        RepairOrderAmendmentServiceEmployeeWorkSessionDTO request,
        int employeeId,
        bool canManageAnySession = false)
    {
        if (!Enum.IsDefined(request.WorkStatus))
            return RepairOrderAmendmentResponse.InvalidStatus;

        var assignment = await _amendmentRepository.GetAssignmentAsync(request.AmendmentServiceEmployeeId);
        if (assignment is null || (!canManageAnySession && assignment.EmployeeId != employeeId))
            return RepairOrderAmendmentResponse.AssignmentNotFound;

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

    public async Task<(RepairOrderAmendmentResponse Response, List<RepairOrderAmendmentServiceEmployeeWorkSessionReadDTO> Sessions)> GetAsync(int assignmentId, int? employeeId = null)
    {
        var assignment = await _amendmentRepository.GetAssignmentAsync(assignmentId);
        if (assignment is null || (employeeId.HasValue && assignment.EmployeeId != employeeId.Value))
            return (RepairOrderAmendmentResponse.AssignmentNotFound, new());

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
