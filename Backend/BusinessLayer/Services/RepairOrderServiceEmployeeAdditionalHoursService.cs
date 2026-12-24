using BusinessLayer.Authorization;
using BusinessLayer.DTOs.RepairOrderServiceEmployeeAdditionalHours;
using BusinessLayer.DTOs.Common;
using BusinessLayer.Exceptions;
using DataAccessLayer.Repositories;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class RepairOrderServiceEmployeeAdditionalHoursService
    {
        private readonly RepairOrderServiceEmployeeAdditionalHoursRepository _repo;
        private readonly RepairOrderService _repairOrderService;
        private readonly VehicleRepairRepository _vehicleRepairRepository;
        private readonly GeneralSettingsService _generalSettingsService;
        private readonly ICurrentUser _currentUser;

        public RepairOrderServiceEmployeeAdditionalHoursService(RepairOrderServiceEmployeeAdditionalHoursRepository repo,
            RepairOrderService repairOrderService, VehicleRepairRepository vehicleRepairRepository,
            GeneralSettingsService generalSettingsService, ICurrentUser currentUser)
        {
            _repo = repo;
            _repairOrderService = repairOrderService;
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

        public async Task<RepairOrderServiceEmployeeAdditionalHoursResponse> Create(CreateRepairOrderServiceEmployeeAdditionalHoursDTO request,
            int employeeId)
        {
            if (!await _repairOrderService.RepairOrderServiceEmployeeExistsAsync(request.RepairOrderServiceEmployeeId))
            {
                return RepairOrderServiceEmployeeAdditionalHoursResponse.RepairOrderServiceEmployeeNotFound;
            }

            var repairOrderServiceEmployee = await _repairOrderService.GetRepairOrderServiceEmployee(request.RepairOrderServiceEmployeeId);

            if (repairOrderServiceEmployee is null)
            {
                return RepairOrderServiceEmployeeAdditionalHoursResponse.RepairOrderServiceEmployeeNotFound;
            }

            if (IsMechanic)
            {
                var currentEmployeeId = _currentUser.EmployeeId ?? throw new ForbiddenAccessException();
                if (repairOrderServiceEmployee.EmployeeId != currentEmployeeId)
                    throw new ForbiddenAccessException();
            }

            if (await _vehicleRepairRepository.IsCompletedAsync(repairOrderServiceEmployee!.RepairOrderService.RepairOrderId))
                return RepairOrderServiceEmployeeAdditionalHoursResponse.VehicleRepairCompleted;

            var serviceDetails = await _repairOrderService.GetRepairOrderServiceDetailsAsync(request.RepairOrderServiceEmployeeId);

            if (serviceDetails == null)
            {
                return RepairOrderServiceEmployeeAdditionalHoursResponse.Failed;
            }

            if (repairOrderServiceEmployee.AllocatedStandardLaborHours >= serviceDetails.TotalWorkingHours)
            {
                return RepairOrderServiceEmployeeAdditionalHoursResponse.AllocatedStandardLaborHoursExceeded;
            }

            var difference = serviceDetails.TotalWorkingHours - repairOrderServiceEmployee.AllocatedStandardLaborHours;

            if (difference < request.RequestedHours)
            {
                return RepairOrderServiceEmployeeAdditionalHoursResponse.RequestedAdditionalHoursExceedActualExcessHours;
            }


            var additionalHours = new DataAccessLayer.Entities.RepairOrderServiceEmployeeAdditionalHour
            {
                RepairOrderServiceEmployeeId = request.RepairOrderServiceEmployeeId,
                RequestedHours = request.RequestedHours,
                Reason = request.Reason,
                Status = (byte)request.Status,
                RequestedById = employeeId,
            };

            var success = await _repo.CreateRepairOrderServiceEmployeeAdditionalHoursAsync(additionalHours);
            if (!success)
            {
                return RepairOrderServiceEmployeeAdditionalHoursResponse.FailedToCreate;
            }

            return RepairOrderServiceEmployeeAdditionalHoursResponse.Success;
        }

        public async Task<RepairOrderServiceEmployeeAdditionalHoursStatisticsDTO> GetStatisticsAsync()
        {
            var (pendingRequests, approvedRequests, partiallyApprovedRequests, rejectedRequests, approvedAdditionalHours) =
                await _repo.GetStatisticsAsync(MechanicScopeEmployeeId);

            return new RepairOrderServiceEmployeeAdditionalHoursStatisticsDTO
            {
                PendingRequests = pendingRequests,
                ApprovedRequests = approvedRequests,
                PartiallyApprovedRequests = partiallyApprovedRequests,
                RejectedRequests = rejectedRequests,
                ApprovedAdditionalHours = approvedAdditionalHours
            };
        }


        public async Task<RepairOrderServiceEmployeeAdditionalHoursResponse> ReviewAdditionalHoursRequestAsync(ReviewAdditionalHoursRequestDTO request, int employeeId)
        {
            if (! await _repo.DoesAdditionalHoursRequestExists(request.AdditionalHoursRequestId))
            {
                return RepairOrderServiceEmployeeAdditionalHoursResponse.AdditionalHoursRequestNotFound;
            }

            var additionalHoursRequest = await _repo.GetAdditionalHoursRequestByIdAsync(request.AdditionalHoursRequestId);

            if (request.Status == RepairOrderServiceEmployeeAdditionalHourStatus.PartiallyApproved 
                && request.ApprovedHours == null)
            {
                return RepairOrderServiceEmployeeAdditionalHoursResponse.ApprovedHoursRequiredForPartialApproval;
            }

            if (request.Status == RepairOrderServiceEmployeeAdditionalHourStatus.PartiallyApproved &&
                request.ApprovedHours >= additionalHoursRequest.RequestedHours)
            {
                return RepairOrderServiceEmployeeAdditionalHoursResponse.ApprovedHoursMustBeLessThanRequestedHours;
            }

            additionalHoursRequest.Status = (byte)request.Status;
            additionalHoursRequest.Reason = request.Reason;
            additionalHoursRequest.ApprovedHours = request.ApprovedHours;
            additionalHoursRequest.ReviewedById = employeeId;
            additionalHoursRequest.ReviewedAt = DateTime.UtcNow;
            additionalHoursRequest.ReviewNotes = request.ReviewNotes;

            var success = await _repo.UpdateAdditionalHoursRequestAsync(additionalHoursRequest);
            if (!success)
            {
                return RepairOrderServiceEmployeeAdditionalHoursResponse.Failed;
            }

            return RepairOrderServiceEmployeeAdditionalHoursResponse.Success;
        }

        public async Task<PagedResponseDTO<RepairOrderServiceEmployeeAdditionalHoursListDTO>> GetRequestsAsync(
            RepairOrderServiceEmployeeAdditionalHoursQueryDTO query)
        {
            var (requests, totalCount) = await _repo.GetRequestsAsync(
                query.SearchTerm,
                query.Status.HasValue ? (byte?)query.Status.Value : null,
                query.DateFrom?.Date,
                query.DateTo?.Date.AddDays(1),
                query.Page,
                query.PageSize,
                MechanicScopeEmployeeId);

            var data = new List<RepairOrderServiceEmployeeAdditionalHoursListDTO>();
            foreach (var request in requests)
            {
                data.Add(new RepairOrderServiceEmployeeAdditionalHoursListDTO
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

            return new PagedResponseDTO<RepairOrderServiceEmployeeAdditionalHoursListDTO>
            {
                Data = data,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }
    }
}
