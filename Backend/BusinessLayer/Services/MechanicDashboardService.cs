using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Dashboard;
using BusinessLayer.DTOs.MechanicDashboard;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public sealed class MechanicDashboardService
{
    private readonly MechanicDashboardRepository _repository;
    private readonly GeneralSettingsService _generalSettingsService;

    public MechanicDashboardService(
        MechanicDashboardRepository repository,
        GeneralSettingsService generalSettingsService)
    {
        _repository = repository;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<MechanicDashboardStatsDTO> GetStatsAsync(int employeeId)
    {
        var settings = await _generalSettingsService.GetGeneralSettingsAsync();
        DateTime now = DateTime.UtcNow;
        var convertedDateTimeToLocal = await _generalSettingsService.ConvertUtcToLocalTimeAsync(now);
        var stats = await _repository.GetMechanicDashboardStatsAsync(employeeId, convertedDateTimeToLocal, settings.TimeZoneId);

        return new MechanicDashboardStatsDTO
        {
            TotalAssignedRepairOrders = stats.TotalAssignedRepairOrders,
            TotalRepairOrdersInProgress = stats.TotalRepairOrdersInProgress,
            TotalPendingTasks = stats.TotalPendingTasks,
            TotalCompletedRepairOrdersToday = stats.TotalCompletedRepairOrdersToday

        };
    }

    public async Task<List<MechanicActiveRepairOrderDTO>> GetActiveRepairOrdersAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        var orders = await _repository.GetActiveRepairOrdersAsync(employeeId);

        return orders.Select(order => new MechanicActiveRepairOrderDTO
        {
            RepairOrderId = order.RepairOrderId,
            OrderNumber = order.OrderNumber,
            VehicleMake = order.VehicleMake,
            VehicleModel = order.VehicleModel,
            PlateNumber = order.PlateNumber,
            AssignedServices = order.AssignedServices.Select(service => new MechanicActiveRepairOrderServiceDTO
            {
                ServiceName = service.ServiceName,
            }).ToList(),
            Status = Enum.IsDefined(typeof(RepairOrderStatus), order.RepairOrderStatus)
                ? ((RepairOrderStatus)order.RepairOrderStatus).ToString()
                : string.Empty,
            DateAssigned = order.DateAssigned,
        }).ToList();
    }
}
