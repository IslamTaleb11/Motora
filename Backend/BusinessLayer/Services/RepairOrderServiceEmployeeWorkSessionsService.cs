using BusinessLayer.Authorization;
using BusinessLayer.Exceptions;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Enums;

namespace BusinessLayer.Services
{
    public class RepairOrderServiceEmployeeWorkSessionsService
    {
        private readonly RepairOrderServiceEmployeeWorkSessionsRepository _repo;
        private readonly RepairOrderService _repairOrderService;
        private readonly StockReservationService _stockReservationService;
        private readonly VehicleRepairRepository _vehicleRepairRepository;

        private readonly VehicleRepairService _vehicleRepairService;
        private readonly ICurrentUser _currentUser;
        public RepairOrderServiceEmployeeWorkSessionsService(RepairOrderServiceEmployeeWorkSessionsRepository repo, 
            RepairOrderService repairOrderService, StockReservationService stockReservationService,
            VehicleRepairService vehicleRepairService, VehicleRepairRepository vehicleRepairRepository,
            ICurrentUser currentUser)
        {
            _repo = repo;
            _repairOrderService = repairOrderService;
            _stockReservationService = stockReservationService;
            _vehicleRepairService = vehicleRepairService;
            _vehicleRepairRepository = vehicleRepairRepository;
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


        private async Task<RepairOrderServiceEmployeeWorkSessionsResponse> Create(int RepairOrderServiceEmployeeId, int employeeId)
        {
            var affectedRows = 0;
            var workSession = new RepairOrderServiceEmployeeWorkSession
            {
                RepairOrderServiceEmployeeId = RepairOrderServiceEmployeeId,
                StartedAt = DateTime.UtcNow,
                StartedById = employeeId,
                CreatedAt = DateTime.UtcNow,
            };

            affectedRows = await _repo.AddAsync(workSession);
            return affectedRows > 0
                ? RepairOrderServiceEmployeeWorkSessionsResponse.Success
                : RepairOrderServiceEmployeeWorkSessionsResponse.Failed;
        }

        public async Task<RepairOrderServiceEmployeeWorkSessionsResponse> CreateOrUpdateWorkSession(
            int RepairOrderServiceEmployeeId,
            int employeeId, RepairOrderServiceEmployeeWorkStatus workStatus)
        {

            if(!await _repairOrderService.RepairOrderServiceEmployeeExistsAsync(RepairOrderServiceEmployeeId))
            {
                return RepairOrderServiceEmployeeWorkSessionsResponse.RepairOrderServiceEmployeeNotFound;
            }


            if (await _repairOrderService.GetRepairOrderServiceEmployeeWorkStatusAsync(RepairOrderServiceEmployeeId) 
                == RepairOrderServiceEmployeeWorkStatus.Completed)
            {
                return RepairOrderServiceEmployeeWorkSessionsResponse.RepairOrderServiceEmployeeCompleted;
            }

            var repairOrderServiceEmployee = await _repairOrderService.GetRepairOrderServiceEmployee(RepairOrderServiceEmployeeId);

            if (repairOrderServiceEmployee is null)
            {
                return RepairOrderServiceEmployeeWorkSessionsResponse.RepairOrderServiceEmployeeNotFound;
            }

            EnsureAssignmentOwnership(repairOrderServiceEmployee.EmployeeId);

            if (await _vehicleRepairRepository.IsCompletedAsync(repairOrderServiceEmployee.RepairOrderService.RepairOrderId))
            {
                return RepairOrderServiceEmployeeWorkSessionsResponse.VehicleRepairCompleted;
            }

            if (!await _repo.HasWorkSessionsAsync(RepairOrderServiceEmployeeId))
            {
                if (await _repo.HasEmployeeInProgressWorkSessionAsync(repairOrderServiceEmployee.EmployeeId))
                {
                    return RepairOrderServiceEmployeeWorkSessionsResponse.CantStartNewWorkSessionWhileAnotherIsInProgress;
                }

                if (repairOrderServiceEmployee != null)
                {
                    if (!await _repairOrderService.UpdateRepairOrderServiceEmployeeAsync(repairOrderServiceEmployee, workStatus))
                    {
                        return RepairOrderServiceEmployeeWorkSessionsResponse.Failed;
                    }
                }
                if (!await _vehicleRepairService.StartAsync(repairOrderServiceEmployee.RepairOrderService.RepairOrderId))
                {
                    return RepairOrderServiceEmployeeWorkSessionsResponse.Failed;
                }
                return await Create(RepairOrderServiceEmployeeId, employeeId);
            }

            var latestWorkSession = await _repo.GetLatestWorkSession(RepairOrderServiceEmployeeId);

            if (latestWorkSession is null)
            {
                return RepairOrderServiceEmployeeWorkSessionsResponse.Failed;
            }

            if (latestWorkSession.EndedAt.HasValue)
            {
                if (await _repo.HasEmployeeInProgressWorkSessionAsync(repairOrderServiceEmployee.EmployeeId))
                {
                    return RepairOrderServiceEmployeeWorkSessionsResponse.CantStartNewWorkSessionWhileAnotherIsInProgress;
                }
                if (!await _repairOrderService.UpdateRepairOrderServiceEmployeeAsync(repairOrderServiceEmployee, workStatus))
                {
                    return RepairOrderServiceEmployeeWorkSessionsResponse.Failed;
                }

                await _vehicleRepairService.StartAsync(repairOrderServiceEmployee.RepairOrderService.RepairOrderId);
                return await Create(RepairOrderServiceEmployeeId, employeeId);
            }

            if (await _repo.HasEmployeeInProgressWorkSessionAsync(repairOrderServiceEmployee.EmployeeId)
                && latestWorkSession.RepairOrderServiceEmployeeId != repairOrderServiceEmployee.Id)
            {
                return RepairOrderServiceEmployeeWorkSessionsResponse.CantStartNewWorkSessionWhileAnotherIsInProgress;
            }

            bool vehicleRepairExists = await _vehicleRepairService.VehicleRepairExistsAsync(repairOrderServiceEmployee.RepairOrderService.RepairOrderId);

            await _repo.CompleteWorkSessionAsync(
                latestWorkSession,
                repairOrderServiceEmployee.Id,
                workStatus,
                employeeId, vehicleRepairExists);

            return RepairOrderServiceEmployeeWorkSessionsResponse.Success;
        }
    }
}

         
