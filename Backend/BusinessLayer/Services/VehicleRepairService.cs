using BusinessLayer.DTOs.RepairOrders;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public sealed class VehicleRepairService
{
    private readonly VehicleRepairRepository _repository;
    private readonly RepairOrderService _repairOrderService;
    private readonly RepairOrderAmendmentService _repairOrderAmendmentService;
    private readonly StockReservationService _stockReservationService;
    private readonly RepairOrderEmployeeEarningService _repairOrderEmployeeEarningService;

    public VehicleRepairService(
        VehicleRepairRepository repository,
        RepairOrderService repairOrderService, 
        RepairOrderAmendmentService repairOrderAmendmentService,
        StockReservationService stockReservationService, 
        RepairOrderEmployeeEarningService repairOrderEmployeeEarningService)
    {
        _repository = repository;
        _repairOrderService = repairOrderService;
        _repairOrderAmendmentService = repairOrderAmendmentService;
        _stockReservationService = stockReservationService;
        _repairOrderEmployeeEarningService = repairOrderEmployeeEarningService;
    }

    public async Task<bool> VehicleRepairExistsAsync(int repairOrderId)
    {
        return await _repository.VehicleRepairExistsAsync(repairOrderId);
    }

    private async Task<bool> VehicleRepairExistsAndCanBeCheckedAsync(int repairOrderId)
    {
        var vehicleRepair = await _repository.GetVehicleRepairByRepairOrderIdAsync(repairOrderId);
        return vehicleRepair != null &&
            (vehicleRepair.Status == (byte)VehicleRepairStatus.InProgress ||
             vehicleRepair.Status == (byte)VehicleRepairStatus.Completed);
    }

    public async Task<bool> Create(int repairOrderId)
    {
       return await _repository.Create(repairOrderId);
    }

    public async Task<bool> StartAsync(int repairOrderId)
    {
        return await _repository.SetInProgressAsync(repairOrderId) == 1;
    }

    private async Task<VehiclesRepair?> GetVehicleRepairByRepairOrderIdAsync(int repairOrderId)
    {
        return await _repository.GetVehicleRepairByRepairOrderIdAsync(repairOrderId);
    }

    private async Task<bool> SaveChangesAsync()
    {
        return await _repository.SaveChangesAsync();
    }

    public async Task<VehicleRepairResponse> ApplyChecks(int repairOrderId)
    {
        if (!await _repairOrderService.IsRepairOrderReadyForRepairAsync(repairOrderId))
            return VehicleRepairResponse.RepairOrderNotFound;

        if (!await VehicleRepairExistsAndCanBeCheckedAsync(repairOrderId))
        {
            return VehicleRepairResponse.VehicleRepairNotFoundOrInProgress;
        }

        if (await _repairOrderService.HasActiveWorkSessionsAsync(repairOrderId) ||
            await _repairOrderAmendmentService.HasActiveWorkSessionsAsync(repairOrderId))
        {
            return VehicleRepairResponse.ActiveWorkSessionsExist;
        }

        if (await _repairOrderService.HasPendingAdditionalHoursAsync(repairOrderId) ||
            await _repairOrderAmendmentService.HasPendingAdditionalHoursAsync(repairOrderId))
        {
            return VehicleRepairResponse.PendingAdditionalHoursExist;
        }

        if (await _stockReservationService.HasActiveStockReservationsAsync(repairOrderId))
        {
            return VehicleRepairResponse.ActiveStockReservationsExist;
        }

        return VehicleRepairResponse.Success;
    }

    public async Task<VehicleRepairResponse> CompleteVehicleRepairAsync(int repairOrderId)
    {
        var checkResult = await ApplyChecks(repairOrderId);
        if (checkResult != VehicleRepairResponse.Success)
        {
            return checkResult;
        }

        VehiclesRepair? vehicleRepair = await GetVehicleRepairByRepairOrderIdAsync(repairOrderId);
        
        if (vehicleRepair == null)
        {
            return VehicleRepairResponse.VehicleRepairNotFound;
        }

        if (vehicleRepair.Status == (byte)VehicleRepairStatus.Completed)
        {
            return VehicleRepairResponse.Success;
        }

        vehicleRepair.Status = (byte)VehicleRepairStatus.Completed;
        vehicleRepair.EndDateTime = DateTime.UtcNow;

        if (!await SaveChangesAsync())
        {
            return VehicleRepairResponse.Failed;
        }

        return VehicleRepairResponse.Success;
    }

    public async Task<VehicleRepairResponse> FinalizeEmployeeCompensation(int repairOrderId)
    {
        var vehicleRepair = await GetVehicleRepairByRepairOrderIdAsync(repairOrderId);
        if (vehicleRepair == null)
        {
            return VehicleRepairResponse.VehicleRepairNotFound;
        }

        if (vehicleRepair.Status != (byte)VehicleRepairStatus.Completed)
        {
            return VehicleRepairResponse.VehicleRepairNotFoundOrInProgress;
        }

        var repairOrderServiceEmployees = await _repairOrderService.GetCompletedRepairOrderServiceEmployeesAsync(repairOrderId);

        var earningsDTOs = new List<CreateRepairOrderEmployeeEarningDTO>();


        foreach (var serviceEmployeeGrouped in repairOrderServiceEmployees.GroupBy(e => e.EmployeeId))
        {

            var createRepairOrderEmployeeEarningDTO = new CreateRepairOrderEmployeeEarningDTO();
            createRepairOrderEmployeeEarningDTO.EmployeeId = serviceEmployeeGrouped.Key;
            createRepairOrderEmployeeEarningDTO.RepairOrderId = repairOrderId;
            createRepairOrderEmployeeEarningDTO.FinalizedAt = DateTime.UtcNow;
            createRepairOrderEmployeeEarningDTO.Details = new List<CreateRepairOrderEmployeeEarningDetailDTO>();


            foreach (var serviceEmployee in serviceEmployeeGrouped)
            {
                if (serviceEmployee.CompensationType == (byte)CompensationType.Hourly)
                {

                    createRepairOrderEmployeeEarningDTO.Details.Add(new CreateRepairOrderEmployeeEarningDetailDTO
                    {
                        EarningType = serviceEmployee.CompensationType,
                        Description = "Hourly Compensation",
                        Quantity = serviceEmployee.WorkingDuration,
                        Rate = serviceEmployee.CompensationRate,
                        Amount = serviceEmployee.WorkingDuration * serviceEmployee.CompensationRate
                    });
                }
                else if (serviceEmployee.CompensationType == (byte)CompensationType.FlatRate)
                {
                    decimal totalHours =
                        serviceEmployee.AllocatedHours + serviceEmployee.AdditionalWorkingHours;
                    createRepairOrderEmployeeEarningDTO.Details.Add(new CreateRepairOrderEmployeeEarningDetailDTO
                    {
                        EarningType = serviceEmployee.CompensationType,
                        Description = "Flat Rate Compensation",
                        Quantity = serviceEmployee.AllocatedHours + serviceEmployee.AdditionalWorkingHours,
                        Rate = serviceEmployee.CompensationRate,
                        Amount = totalHours * serviceEmployee.CompensationRate
                    });
                }
            }

            createRepairOrderEmployeeEarningDTO.TotalEarnings = createRepairOrderEmployeeEarningDTO.Details.Sum(d => d.Amount);
            earningsDTOs.Add(createRepairOrderEmployeeEarningDTO);
        }

        if (earningsDTOs.Count > 0 && !await _repairOrderEmployeeEarningService.CreateAsync(earningsDTOs))
        {
            return VehicleRepairResponse.Failed;
        }

        var amendmentServiceEmployees = await _repairOrderAmendmentService.GetCompletedRepairOrderAmendmentServiceEmployeesAsync(repairOrderId);

        if (amendmentServiceEmployees.Count == 0)
        {
            return VehicleRepairResponse.Success;
        }

        Dictionary<int, List<RepairOrderEmployeeEarningDetail>> amendmentServicesByEmployee = new Dictionary<int, List<RepairOrderEmployeeEarningDetail>>();

        foreach (var amendmentServicesGrouped in amendmentServiceEmployees.GroupBy(s => s.EmployeeId))
        {
            foreach (var amendmentService in amendmentServicesGrouped)
            {
                if (amendmentService.CompensationType == (byte)CompensationType.Hourly)
                {
                    var detail = new RepairOrderEmployeeEarningDetail
                    {
                        EarningType = amendmentService.CompensationType,
                        Description = "Amendment Service Compensation",
                        Quantity = amendmentService.WorkingDuration,
                        Rate = amendmentService.CompensationRate,
                        Amount = amendmentService.WorkingDuration * amendmentService.CompensationRate,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    };

                    if (!amendmentServicesByEmployee.ContainsKey(amendmentService.EmployeeId))
                    {
                        amendmentServicesByEmployee[amendmentService.EmployeeId] = new List<RepairOrderEmployeeEarningDetail>();
                    }
                    amendmentServicesByEmployee[amendmentService.EmployeeId].Add(detail);
                }
                else if (amendmentService.CompensationType == (byte)CompensationType.FlatRate)
                {
                    decimal totalHours = amendmentService.AllocatedHours + amendmentService.AdditionalWorkingHours;
                    var detail = new RepairOrderEmployeeEarningDetail
                    {
                        EarningType = amendmentService.CompensationType,
                        Description = "Amendment Service Compensation",
                        Quantity = totalHours,
                        Rate = amendmentService.CompensationRate,
                        Amount = totalHours * amendmentService.CompensationRate,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    };

                    if (!amendmentServicesByEmployee.ContainsKey(amendmentService.EmployeeId))
                    {
                        amendmentServicesByEmployee[amendmentService.EmployeeId] = new List<RepairOrderEmployeeEarningDetail>();
                    }
                    amendmentServicesByEmployee[amendmentService.EmployeeId].Add(detail);
                }
            }
        }

        if (amendmentServicesByEmployee.Count > 0 &&
            !await _repairOrderEmployeeEarningService.CreateWithDictionary(repairOrderId, amendmentServicesByEmployee))
        {
            return VehicleRepairResponse.Failed;
        }

        return VehicleRepairResponse.Success;
    }
}
