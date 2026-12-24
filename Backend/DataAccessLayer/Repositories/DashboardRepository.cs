using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories
{
    public class DashboardRepository
    {
        private readonly AppDbContext _db;
        public DashboardRepository(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Restricts repair-order based queries to orders with at least one
        /// service assignment for the given mechanic. Null means unscoped.
        /// </summary>
        private static IQueryable<RepairOrder> FilterAssignedRepairOrders(
            IQueryable<RepairOrder> query, int? assignedEmployeeId)
        {
            if (!assignedEmployeeId.HasValue)
                return query;

            var employeeId = assignedEmployeeId.Value;
            return query.Where(order => order.RepairOrderServices.Any(service =>
                service.RepairOrderServiceEmployees.Any(assignment => assignment.EmployeeId == employeeId)));
        }

        private static IQueryable<VehiclesRepair> FilterAssignedVehicleRepairs(
            IQueryable<VehiclesRepair> query, int? assignedEmployeeId)
        {
            if (!assignedEmployeeId.HasValue)
                return query;

            var employeeId = assignedEmployeeId.Value;
            return query.Where(repair => repair.RepairOrder.RepairOrderServices.Any(service =>
                service.RepairOrderServiceEmployees.Any(assignment => assignment.EmployeeId == employeeId)));
        }

        private async Task<List<RecentActivityModel>> GetVehicleCheckInRecentActivitiesAsync(DateTime rangeStart, DateTime rangeEnd)
        {
            return await _db.VehicleCheckIns
                .AsNoTracking()
                .Where(vci => vci.CheckedInAt >= rangeStart && vci.CheckedInAt < rangeEnd)
                .OrderByDescending(vci => vci.CheckedInAt)
                .Select(vci => new RecentActivityModel
                {
                    ActivityType = ActivityType.VehicleCheckedInForInspection,
                    Description = "Vehicle checked in for inspection.",
                    ReferenceNumber = vci.Id.ToString(),
                    PerformedBy = vci.Customer.FirstName + " " + vci.Customer.LastName,
                    CreatedAt = vci.CheckedInAt,
                    RelatedEntityId = vci.Id,
                    RelatedEntityType = ActivityEntityType.VehicleCheckIn
                })
                .ToListAsync();
        }

        private async Task<List<RecentActivityModel>> GetRepairOrderCreatedRecentActivitiesAsync(
            DateTime rangeStart, DateTime rangeEnd, int? assignedEmployeeId)
        {
            var query = _db.RepairOrders
                .AsNoTracking()
                .Where(ro => ro.CreatedAt >= rangeStart && ro.CreatedAt < rangeEnd);
            query = FilterAssignedRepairOrders(query, assignedEmployeeId);

            return await query
                .OrderByDescending(ro => ro.CreatedAt)
                .Select(ro => new RecentActivityModel
                {
                    ActivityType = ActivityType.RepairOrderCreatedFromInspection,
                    Description = "Repair order created from inspection.",
                    ReferenceNumber = ro.OrderNumber,
                    PerformedBy = ro.VehicleInspection.VehicleCheckIn.Customer.FirstName + " " + ro.VehicleInspection.VehicleCheckIn.Customer.LastName,
                    CreatedAt = ro.CreatedAt,
                    RelatedEntityId = ro.Id,
                    RelatedEntityType = ActivityEntityType.RepairOrder
                })
                .ToListAsync();
        }

        private async Task<List<RecentActivityModel>> GetRepairOrderApprovedRecentActivitiesAsync(
            DateTime rangeStart, DateTime rangeEnd, int? assignedEmployeeId)
        {
            var query = _db.RepairOrders
                .AsNoTracking()
                .Where(ro => ro.Status == (byte)RepairOrderStatus.Accepted
                    && ro.UpdatedAt != null
                    && ro.UpdatedAt >= rangeStart
                    && ro.UpdatedAt < rangeEnd);
            query = FilterAssignedRepairOrders(query, assignedEmployeeId);

            return await query
                .OrderByDescending(ro => ro.UpdatedAt)
                .Select(ro => new RecentActivityModel
                {
                    ActivityType = ActivityType.CustomerApprovedRepairEstimate,
                    Description = "Customer approved repair estimate.",
                    ReferenceNumber = ro.OrderNumber,
                    PerformedBy = ro.VehicleInspection.VehicleCheckIn.Customer.FirstName + " " + ro.VehicleInspection.VehicleCheckIn.Customer.LastName,
                    CreatedAt = ro.UpdatedAt!.Value,
                    RelatedEntityId = ro.Id,
                    RelatedEntityType = ActivityEntityType.RepairOrder
                })
                .ToListAsync();
        }

        private async Task<List<RecentActivityModel>> GetRepairWorkStartedRecentActivitiesAsync(
            DateTime rangeStart, DateTime rangeEnd, int? assignedEmployeeId)
        {
            var query = _db.VehiclesRepairs
                .AsNoTracking()
                .Where(vr => vr.StartDateTime >= rangeStart && vr.StartDateTime < rangeEnd);
            query = FilterAssignedVehicleRepairs(query, assignedEmployeeId);

            return await query
                .OrderByDescending(vr => vr.StartDateTime)
                .Select(vr => new RecentActivityModel
                {
                    ActivityType = ActivityType.TechnicianStartedRepairWork,
                    Description = "Technician started repair work.",
                    ReferenceNumber = vr.RepairOrder.OrderNumber,
                    PerformedBy = null,
                    CreatedAt = vr.StartDateTime,
                    RelatedEntityId = vr.Id,
                    RelatedEntityType = ActivityEntityType.VehicleRepair
                })
                .ToListAsync();
        }

        private async Task<List<RecentActivityModel>> GetRepairCompletedRecentActivitiesAsync(
            DateTime rangeStart, DateTime rangeEnd, int? assignedEmployeeId)
        {
            var query = _db.VehiclesRepairs
                .AsNoTracking()
                .Where(vr => vr.Status == (byte)VehicleRepairStatus.Completed
                    && vr.EndDateTime != null
                    && vr.EndDateTime >= rangeStart
                    && vr.EndDateTime < rangeEnd);
            query = FilterAssignedVehicleRepairs(query, assignedEmployeeId);

            return await query
                .OrderByDescending(vr => vr.EndDateTime)
                .Select(vr => new RecentActivityModel
                {
                    ActivityType = ActivityType.RepairCompleted,
                    Description = "Repair completed.",
                    ReferenceNumber = vr.RepairOrder.OrderNumber,
                    PerformedBy = null,
                    CreatedAt = vr.EndDateTime!.Value,
                    RelatedEntityId = vr.Id,
                    RelatedEntityType = ActivityEntityType.VehicleRepair
                })
                .ToListAsync();
        }

        private async Task<List<RecentActivityModel>> GetInvoicePaidRecentActivitiesAsync(
            DateTime rangeStart, DateTime rangeEnd, int? assignedEmployeeId)
        {
            var query = _db.RepairOrdersInvoices
                .AsNoTracking()
                .Where(roi => roi.Status == (byte)RepairOrderInvoiceStatus.Paid
                    && roi.UpdatedAt != null
                    && roi.UpdatedAt >= rangeStart
                    && roi.UpdatedAt < rangeEnd);

            if (assignedEmployeeId.HasValue)
            {
                var employeeId = assignedEmployeeId.Value;
                query = query.Where(roi => roi.RepairOrder.RepairOrderServices.Any(service =>
                    service.RepairOrderServiceEmployees.Any(assignment => assignment.EmployeeId == employeeId)));
            }

            return await query
                .OrderByDescending(roi => roi.UpdatedAt)
                .Select(roi => new RecentActivityModel
                {
                    ActivityType = ActivityType.CustomerInvoicePaidInFull,
                    Description = "Customer invoice paid in full.",
                    ReferenceNumber = roi.InvoiceNumber,
                    PerformedBy = roi.RepairOrder.VehicleInspection.VehicleCheckIn.Customer.FirstName + " " + roi.RepairOrder.VehicleInspection.VehicleCheckIn.Customer.LastName,
                    CreatedAt = roi.UpdatedAt!.Value,
                    RelatedEntityId = roi.Id,
                    RelatedEntityType = ActivityEntityType.RepairOrderInvoice
                })
                .ToListAsync();
        }

        private async Task<List<RecentActivityModel>> GetPartsPurchaseReceivedRecentActivitiesAsync(DateTime rangeStart, DateTime rangeEnd)
        {
            return await _db.PartsPurchases
                .AsNoTracking()
                .Where(pp => pp.Status == PurchaseStatus.Received
                    && pp.UpdatedAt != null
                    && pp.UpdatedAt >= rangeStart
                    && pp.UpdatedAt < rangeEnd)
                .OrderByDescending(pp => pp.UpdatedAt)
                .Select(pp => new RecentActivityModel
                {
                    ActivityType = ActivityType.PartsPurchaseReceivedIntoStock,
                    Description = "Parts purchase received into stock.",
                    ReferenceNumber = pp.PurchaseNumber,
                    PerformedBy = null,
                    CreatedAt = pp.UpdatedAt!.Value,
                    RelatedEntityId = pp.Id,
                    RelatedEntityType = ActivityEntityType.PartsPurchase
                })
                .ToListAsync();
        }

        private async Task<List<RecentActivityModel>> GetEmployeePayrollPaymentRecentActivitiesAsync(DateTime rangeStart, DateTime rangeEnd)
        {
            return await _db.EmployeePayments
                .AsNoTracking()
                .Where(ep => ep.CreatedAt >= rangeStart && ep.CreatedAt < rangeEnd)
                .OrderByDescending(ep => ep.CreatedAt)
                .Select(ep => new RecentActivityModel
                {
                    ActivityType = ActivityType.EmployeePayrollPaymentRecorded,
                    Description = "Employee payroll payment recorded.",
                    ReferenceNumber = ep.Id.ToString(),
                    PerformedBy = ep.CreatedBy.User.Person.FirstName + " " + ep.CreatedBy.User.Person.LastName,
                    CreatedAt = ep.CreatedAt,
                    RelatedEntityId = ep.Id,
                    RelatedEntityType = ActivityEntityType.EmployeePayment
                })
                .ToListAsync();
        }

        public async Task<List<RecentActivityModel>> GetRecentActivitiesAsync(
            DashboardDateRange range,
            IReadOnlyCollection<ActivityType>? allowedTypes = null,
            int? assignedEmployeeId = null)
        {
            if (allowedTypes is { Count: 0 })
                return new List<RecentActivityModel>();

            bool Allows(ActivityType type) =>
                allowedTypes is null || allowedTypes.Contains(type);

            var rangeStart = range.UtcStart;
            var rangeEnd = range.UtcEnd;
            var activities = new List<RecentActivityModel>();

            if (Allows(ActivityType.VehicleCheckedInForInspection))
                activities.AddRange(await GetVehicleCheckInRecentActivitiesAsync(rangeStart, rangeEnd));
            if (Allows(ActivityType.RepairOrderCreatedFromInspection))
                activities.AddRange(await GetRepairOrderCreatedRecentActivitiesAsync(rangeStart, rangeEnd, assignedEmployeeId));
            if (Allows(ActivityType.CustomerApprovedRepairEstimate))
                activities.AddRange(await GetRepairOrderApprovedRecentActivitiesAsync(rangeStart, rangeEnd, assignedEmployeeId));
            if (Allows(ActivityType.TechnicianStartedRepairWork))
                activities.AddRange(await GetRepairWorkStartedRecentActivitiesAsync(rangeStart, rangeEnd, assignedEmployeeId));
            if (Allows(ActivityType.RepairCompleted))
                activities.AddRange(await GetRepairCompletedRecentActivitiesAsync(rangeStart, rangeEnd, assignedEmployeeId));
            if (Allows(ActivityType.CustomerInvoicePaidInFull))
                activities.AddRange(await GetInvoicePaidRecentActivitiesAsync(rangeStart, rangeEnd, assignedEmployeeId));
            if (Allows(ActivityType.PartsPurchaseReceivedIntoStock))
                activities.AddRange(await GetPartsPurchaseReceivedRecentActivitiesAsync(rangeStart, rangeEnd));
            if (Allows(ActivityType.EmployeePayrollPaymentRecorded))
                activities.AddRange(await GetEmployeePayrollPaymentRecentActivitiesAsync(rangeStart, rangeEnd));

            return activities
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .ToList();
        }

        private async Task<decimal> GetTotalRevenue(DashboardDateRange range)
        {
            return await _db.RepairOrdersPayments
                .AsNoTracking()
                .Where(rop => rop.CreatedAt >= range.UtcStart && rop.CreatedAt < range.UtcEnd)
                .SumAsync(rop => rop.Amount);
        }

        private async Task<decimal> GetOutstandindInvoices(DashboardDateRange range)
        {
            return await _db.RepairOrdersInvoices
                .AsNoTracking()
                .Where(roi => roi.Status == (int)RepairOrderInvoiceStatus.Unpaid
                    && roi.CreatedAt >= range.UtcStart && roi.CreatedAt < range.UtcEnd)
                .SumAsync(roi => roi.TotalAmount);
        }

        private async Task<int> GetActiveRpairs(DashboardDateRange range, int? assignedEmployeeId)
        {
            var query = _db.VehiclesRepairs
                .AsNoTracking()
                .Where(vr => vr.Status == (int)VehicleRepairStatus.InProgress
                    && vr.StartDateTime >= range.UtcStart && vr.StartDateTime < range.UtcEnd);
            query = FilterAssignedVehicleRepairs(query, assignedEmployeeId);
            return await query.CountAsync();
        }

        private async Task<int> GetPendingApprovalsCount(DashboardDateRange range, int? assignedEmployeeId)
        {
            var query = _db.RepairOrders
                .AsNoTracking()
                .Where(ro => ro.Status == (byte)RepairOrderStatus.ApprovalPending
                    && ro.CreatedAt >= range.UtcStart && ro.CreatedAt < range.UtcEnd);
            query = FilterAssignedRepairOrders(query, assignedEmployeeId);
            return await query.CountAsync();
        }

        public async Task<DashboardSummaryStatisticsModel> GetSummaryStatistics(
            DashboardDateRange range, int? assignedEmployeeId = null)
        {
            var totalRevenue = await GetTotalRevenue(range);
            var totalOutstandingInvoices = await GetOutstandindInvoices(range);
            var totalActiveRepairs = await GetActiveRpairs(range, assignedEmployeeId);
            var pendingApprovals = await GetPendingApprovalsCount(range, assignedEmployeeId);

            return new DashboardSummaryStatisticsModel
            {
                TotalRevenue = totalRevenue,
                TotalOutstandingInvoices = totalOutstandingInvoices,
                TotalActiveRepairs = totalActiveRepairs,
                PendingApprovals = pendingApprovals
            };
        }

        private async Task<int> GetAcceptedAwaitingWorkCount(DashboardDateRange range, int? assignedEmployeeId)
        {
            var query = _db.RepairOrders
                .AsNoTracking()
                .Where(ro => ro.Status == (byte)RepairOrderStatus.Accepted
                    && (ro.VehiclesRepair == null
                        || (ro.VehiclesRepair.Status != (int)VehicleRepairStatus.Completed
                            && ro.VehiclesRepair.Status != (int)VehicleRepairStatus.Delivered))
                    && ro.CreatedAt >= range.UtcStart && ro.CreatedAt < range.UtcEnd);
            query = FilterAssignedRepairOrders(query, assignedEmployeeId);
            return await query.CountAsync();
        }

        private async Task<int> GetInProgressRepairsCount(DashboardDateRange range, int? assignedEmployeeId)
        {
            var query = _db.VehiclesRepairs
                .AsNoTracking()
                .Where(vr => vr.Status == (int)VehicleRepairStatus.InProgress
                    && vr.StartDateTime >= range.UtcStart && vr.StartDateTime < range.UtcEnd);
            query = FilterAssignedVehicleRepairs(query, assignedEmployeeId);
            return await query.CountAsync();
        }

        private async Task<int> GetCompletedRepairsCount(DashboardDateRange range, int? assignedEmployeeId)
        {
            var query = _db.VehiclesRepairs
                .AsNoTracking()
                .Where(vr => vr.Status == (int)VehicleRepairStatus.Completed
                    && vr.EndDateTime != null
                    && vr.EndDateTime >= range.UtcStart && vr.EndDateTime < range.UtcEnd);
            query = FilterAssignedVehicleRepairs(query, assignedEmployeeId);
            return await query.CountAsync();
        }

        private async Task<int> GetVehiclesCheckedCount(DashboardDateRange range, int? assignedEmployeeId)
        {
            var query = _db.VehicleCheckIns
                .AsNoTracking()
                .Where(vc => vc.CheckedInAt >= range.UtcStart && vc.CheckedInAt < range.UtcEnd);

            if (assignedEmployeeId.HasValue)
            {
                var employeeId = assignedEmployeeId.Value;
                query = query.Where(vc => vc.VehicleInspection != null
                    && vc.VehicleInspection.RepairOrder != null
                    && vc.VehicleInspection.RepairOrder.RepairOrderServices.Any(service =>
                        service.RepairOrderServiceEmployees.Any(assignment => assignment.EmployeeId == employeeId)));
            }

            return await query.CountAsync();
        }

        public async Task<RepairOperationsStatisticsModel> GetRepairOperationsStatisticsAsync(
            DashboardDateRange range, int? assignedEmployeeId = null)
        {
            var awaitingApprovalCount = await GetPendingApprovalsCount(range, assignedEmployeeId);
            var acceptedAwaitingWorkCount = await GetAcceptedAwaitingWorkCount(range, assignedEmployeeId);
            var inProgressCount = await GetInProgressRepairsCount(range, assignedEmployeeId);
            var completedCount = await GetCompletedRepairsCount(range, assignedEmployeeId);
            var vehiclesCheckedCount = await GetVehiclesCheckedCount(range, assignedEmployeeId);
            var vehiclesAwaitingDeliveryCount = completedCount;

            return new RepairOperationsStatisticsModel
            {
                AwaitingApprovalCount = awaitingApprovalCount,
                AcceptedAwaitingWorkCount = acceptedAwaitingWorkCount,
                InProgressCount = inProgressCount,
                CompletedCount = completedCount,
                VehiclesCheckedCount = vehiclesCheckedCount,
                VehiclesAwaitingDeliveryCount = vehiclesAwaitingDeliveryCount
            };
        }

        private async Task<decimal> GetTotalPaymentsReceived(DashboardDateRange range)
        {
            return await _db.RepairOrdersPayments
                .AsNoTracking()
                .Where(rop => rop.PaymentDate >= range.UtcStart && rop.PaymentDate < range.UtcEnd)
                .SumAsync(rop => rop.Amount);
        }

        private async Task<decimal> GetOutstandingCustomerInvoices(DashboardDateRange range)
        {
            return await _db.RepairOrdersInvoices
                .AsNoTracking()
                .Where(roi => roi.Status == (byte)RepairOrderInvoiceStatus.Unpaid
                    && roi.CreatedAt >= range.UtcStart && roi.CreatedAt < range.UtcEnd)
                .SumAsync(roi => roi.TotalAmount);
        }

        private async Task<decimal> GetTotalEmployeePayroll(DashboardDateRange range)
        {
            return await _db.PayrollDetails
                .AsNoTracking()
                .Where(pd => pd.Payroll.Status == (byte)PayrollStatus.Finalized
                    && pd.Payroll.PeriodStart >= range.LocalStartDate
                    && pd.Payroll.PeriodStart < range.LocalEndDate)
                .SumAsync(pd => pd.NetAmount);
        }

        private async Task<decimal> GetRemainingEmployeePayroll(DashboardDateRange range)
        {
            return await _db.PayrollDetails
                .AsNoTracking()
                .Where(pd => pd.Payroll.Status == (byte)PayrollStatus.Finalized
                    && pd.Status == PayrollDetailStatus.Unpaid
                    && pd.Payroll.PeriodStart >= range.LocalStartDate
                    && pd.Payroll.PeriodStart < range.LocalEndDate)
                .SumAsync(pd => pd.NetAmount);
        }

        public async Task<DashboardFinancialSummaryModel> GetFinancialSummaryAsync(DashboardDateRange range)
        {
            var totalPaymentsReceived = await GetTotalPaymentsReceived(range);
            var outstandingCustomerInvoices = await GetOutstandingCustomerInvoices(range);
            var totalEmployeePayroll = await GetTotalEmployeePayroll(range);
            var remainingEmployeePayroll = await GetRemainingEmployeePayroll(range);

            return new DashboardFinancialSummaryModel
            {
                TotalPaymentsReceived = totalPaymentsReceived,
                OutstandingCustomerInvoices = outstandingCustomerInvoices,
                TotalEmployeePayroll = totalEmployeePayroll,
                RemainingEmployeePayroll = remainingEmployeePayroll
            };
        }

        private async Task<int> GetUnpaidCustomerInvoicesCount(DashboardDateRange range)
        {
            return await _db.RepairOrdersInvoices
                .AsNoTracking()
                .CountAsync(roi => roi.Status == (byte)RepairOrderInvoiceStatus.Unpaid
                    && roi.CreatedAt >= range.UtcStart && roi.CreatedAt < range.UtcEnd);
        }

        public async Task<RequiresAttentionModel> GetRequiresAttentionAsync(
            DashboardDateRange range, int? assignedEmployeeId = null)
        {
            var repairOrdersAwaitingCustomerApprovalCount = await GetPendingApprovalsCount(range, assignedEmployeeId);
            var unpaidCustomerInvoicesCount = await GetUnpaidCustomerInvoicesCount(range);
            var vehiclesReadyForDeliveryCount = await GetCompletedRepairsCount(range, assignedEmployeeId);

            return new RequiresAttentionModel
            {
                RepairOrdersAwaitingCustomerApprovalCount = repairOrdersAwaitingCustomerApprovalCount,
                UnpaidCustomerInvoicesCount = unpaidCustomerInvoicesCount,
                VehiclesReadyForDeliveryCount = vehiclesReadyForDeliveryCount,
                TotalRequiresAttentionCount = repairOrdersAwaitingCustomerApprovalCount + unpaidCustomerInvoicesCount + vehiclesReadyForDeliveryCount
            };
        }

        private async Task<int> GetLowStockPartsCount(DashboardDateRange range)
        {
            return await _db.Parts
                .AsNoTracking()
                .CountAsync(p => p.IsActive
                    && p.QuantityInStock < p.MinimumStock
                    && p.CreatedAt >= range.UtcStart
                    && p.CreatedAt < range.UtcEnd);
        }

        private async Task<int> GetOutOfStockPartsCount(DashboardDateRange range)
        {
            return await _db.Parts
                .AsNoTracking()
                .CountAsync(p => p.IsActive
                    && p.QuantityInStock <= 0
                    && p.CreatedAt >= range.UtcStart
                    && p.CreatedAt < range.UtcEnd);
        }

        private async Task<int> GetPendingPurchasesCount(DashboardDateRange range)
        {
            var localStart = range.LocalStartDate.ToDateTime(TimeOnly.MinValue);
            var localEnd = range.LocalEndDate.ToDateTime(TimeOnly.MinValue);

            return await _db.PartsPurchases
                .AsNoTracking()
                .CountAsync(pp => pp.Status == PurchaseStatus.Pending
                    && pp.PurchaseDate >= localStart
                    && pp.PurchaseDate < localEnd);
        }

        public async Task<InventoryOverviewModel> GetInventoryOverviewAsync(DashboardDateRange range)
        {
            var lowStockPartsCount = await GetLowStockPartsCount(range);
            var outOfStockPartsCount = await GetOutOfStockPartsCount(range);
            var pendingPurchasesCount = await GetPendingPurchasesCount(range);

            return new InventoryOverviewModel
            {
                LowStockPartsCount = lowStockPartsCount,
                OutOfStockPartsCount = outOfStockPartsCount,
                PendingPurchasesCount = pendingPurchasesCount
            };
        }

        public async Task<List<RevenuePaymentModel>> GetRevenueChartDataAsync(DashboardDateRange range)
        {
            return await _db.RepairOrdersPayments
                .AsNoTracking()
                .Where(rop => rop.PaymentDate >= range.UtcStart && rop.PaymentDate < range.UtcEnd)
                .Select(rop => new RevenuePaymentModel
                {
                    PaymentDate = rop.PaymentDate,
                    Amount = rop.Amount
                })
                .ToListAsync();
        }
    }
}
