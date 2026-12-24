using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Dashboard;
using BusinessLayer.Exceptions;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services
{
    public class DashboardService
    {
        private readonly DashboardRepository _repository;
        private readonly GeneralSettingsService _generalSettingsService;
        private readonly ICurrentUser _currentUser;

        public DashboardService(
            DashboardRepository repository,
            GeneralSettingsService generalSettingsService,
            ICurrentUser currentUser)
        {
            _repository = repository;
            _generalSettingsService = generalSettingsService;
            _currentUser = currentUser;
        }

        private bool HasFullAccess => _currentUser.HasPermission(Permissions.DashboardFull);
        private bool HasReceptionAccess => _currentUser.HasPermission(Permissions.DashboardReception);
        private bool HasFinancialAccess => _currentUser.HasPermission(Permissions.DashboardFinancial);
        private bool HasOwnAccess => _currentUser.HasPermission(Permissions.DashboardOwn);

        private bool HasAnyDashboardScope =>
            HasFullAccess || HasReceptionAccess || HasFinancialAccess || HasOwnAccess;

        private bool CanViewOperations => HasFullAccess || HasReceptionAccess || HasOwnAccess;
        private bool CanViewFinancial => HasFullAccess || HasFinancialAccess;

        /// <summary>
        /// Mechanics only receive data scoped to their own employee record.
        /// </summary>
        private int? AssignedEmployeeId
        {
            get
            {
                if (!HasOwnAccess || HasFullAccess)
                    return null;

                return _currentUser.EmployeeId ?? throw new ForbiddenAccessException();
            }
        }

        public async Task<DashboardSummaryDTO> GetDashboardSummaryAsync(SummaryStatisticsRequestDTO request)
        {
            if (!HasAnyDashboardScope)
                throw new ForbiddenAccessException();

            return new DashboardSummaryDTO
            {
                SummaryStatistics = await SummaryStatistics(request),
                RepairOperationsStatistics = await GetRepairOperationsStatisticsAsync(request),
                FinancialSummary = await GetFinancialSummaryAsync(request),
                InventoryOverview = await GetInventoryOverviewAsync(request),
                RequiresAttention = await GetRequiresAttentionAsync(request)
            };
        }

        public async Task<DashboardChartsActivityDTO> GetDashboardChartsActivityAsync(SummaryStatisticsRequestDTO request)
        {
            if (!HasAnyDashboardScope)
                throw new ForbiddenAccessException();

            return new DashboardChartsActivityDTO
            {
                RevenueChart = await GetRevenueChartAsync(request),
                RecentActivities = await GetRecentActivitiesAsync(request)
            };
        }

        public async Task<SummaryStatisticsDTO> SummaryStatistics(SummaryStatisticsRequestDTO request)
        {
            if (!HasAnyDashboardScope)
                throw new ForbiddenAccessException();

            var range = await ResolveRangeAsync(request);
            var stats = await _repository.GetSummaryStatistics(range, AssignedEmployeeId);
            var includeFinancial = CanViewFinancial;
            var includeOperations = CanViewOperations;

            return new SummaryStatisticsDTO
            {
                TotalRevenue = includeFinancial ? stats.TotalRevenue : 0,
                TotalOutstandingInvoices = includeFinancial ? stats.TotalOutstandingInvoices : 0,
                TotalActiveRepairs = includeOperations ? stats.TotalActiveRepairs : 0,
                PendingApprovals = includeOperations ? stats.PendingApprovals : 0
            };
        }

        public async Task<RepairOperationsStatisticsDTO> GetRepairOperationsStatisticsAsync(SummaryStatisticsRequestDTO request)
        {
            if (!HasAnyDashboardScope)
                throw new ForbiddenAccessException();

            if (!CanViewOperations)
                return new RepairOperationsStatisticsDTO();

            var range = await ResolveRangeAsync(request);
            var stats = await _repository.GetRepairOperationsStatisticsAsync(range, AssignedEmployeeId);

            return new RepairOperationsStatisticsDTO
            {
                AwaitingApprovalCount = stats.AwaitingApprovalCount,
                AcceptedAwaitingWorkCount = stats.AcceptedAwaitingWorkCount,
                InProgressCount = stats.InProgressCount,
                CompletedCount = stats.CompletedCount,
                VehiclesCheckedCount = stats.VehiclesCheckedCount,
                VehiclesAwaitingDeliveryCount = stats.VehiclesAwaitingDeliveryCount
            };
        }

        public async Task<FinancialSummaryDTO> GetFinancialSummaryAsync(SummaryStatisticsRequestDTO request)
        {
            if (!HasAnyDashboardScope)
                throw new ForbiddenAccessException();

            if (!CanViewFinancial)
                return new FinancialSummaryDTO();

            var range = await ResolveRangeAsync(request);
            var stats = await _repository.GetFinancialSummaryAsync(range);

            return new FinancialSummaryDTO
            {
                TotalPaymentsReceived = stats.TotalPaymentsReceived,
                OutstandingCustomerInvoices = stats.OutstandingCustomerInvoices,
                TotalEmployeePayroll = stats.TotalEmployeePayroll,
                RemainingEmployeePayroll = stats.RemainingEmployeePayroll
            };
        }

        public async Task<InventoryOverviewDTO> GetInventoryOverviewAsync(SummaryStatisticsRequestDTO request)
        {
            if (!HasAnyDashboardScope)
                throw new ForbiddenAccessException();

            // Stock health belongs to operational staff (full access + reception).
            // Purchase counts belong to full access and accounting.
            var includeStock = HasFullAccess || HasReceptionAccess;
            var includePurchases = HasFullAccess || HasFinancialAccess;
            if (!includeStock && !includePurchases)
                return new InventoryOverviewDTO();

            var range = await ResolveRangeAsync(request);
            var stats = await _repository.GetInventoryOverviewAsync(range);

            return new InventoryOverviewDTO
            {
                LowStockPartsCount = includeStock ? stats.LowStockPartsCount : 0,
                OutOfStockPartsCount = includeStock ? stats.OutOfStockPartsCount : 0,
                PendingPurchasesCount = includePurchases ? stats.PendingPurchasesCount : 0
            };
        }

        public async Task<RequiresAttentionDTO> GetRequiresAttentionAsync(SummaryStatisticsRequestDTO request)
        {
            if (!HasAnyDashboardScope)
                throw new ForbiddenAccessException();

            var range = await ResolveRangeAsync(request);
            var stats = await _repository.GetRequiresAttentionAsync(range, AssignedEmployeeId);

            var approvals = CanViewOperations ? stats.RepairOrdersAwaitingCustomerApprovalCount : 0;
            var unpaidInvoices = CanViewFinancial ? stats.UnpaidCustomerInvoicesCount : 0;
            var readyForDelivery = CanViewOperations ? stats.VehiclesReadyForDeliveryCount : 0;

            return new RequiresAttentionDTO
            {
                RepairOrdersAwaitingCustomerApprovalCount = approvals,
                UnpaidCustomerInvoicesCount = unpaidInvoices,
                VehiclesReadyForDeliveryCount = readyForDelivery,
                TotalRequiresAttentionCount = approvals + unpaidInvoices + readyForDelivery
            };
        }

        public async Task<List<RecentActivityDTO>> GetRecentActivitiesAsync(SummaryStatisticsRequestDTO request)
        {
            if (!HasAnyDashboardScope)
                throw new ForbiddenAccessException();

            var allowedTypes = ResolveAllowedActivityTypes();
            if (allowedTypes is { Count: 0 })
                return new List<RecentActivityDTO>();

            var range = await ResolveRangeAsync(request);
            var activities = await _repository.GetRecentActivitiesAsync(range, allowedTypes, AssignedEmployeeId);

            var dtos = new List<RecentActivityDTO>();
            foreach (var activity in activities)
            {
                dtos.Add(new RecentActivityDTO
                {
                    ActivityType = activity.ActivityType,
                    Description = activity.Description,
                    ReferenceNumber = activity.ReferenceNumber,
                    PerformedBy = activity.PerformedBy,
                    CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(activity.CreatedAt),
                    RelatedEntityId = activity.RelatedEntityId,
                    RelatedEntityType = activity.RelatedEntityType
                });
            }

            return dtos;
        }

        /// <summary>
        /// Returns null for unrestricted (full) access; otherwise the specific
        /// activity categories allowed for the caller's dashboard scope.
        /// </summary>
        private IReadOnlyCollection<ActivityType>? ResolveAllowedActivityTypes()
        {
            if (HasFullAccess)
                return null;

            var allowed = new HashSet<ActivityType>();

            if (HasReceptionAccess)
            {
                // Operational/customer/workflow activity only - no financial,
                // payroll, or purchasing events.
                allowed.Add(ActivityType.VehicleCheckedInForInspection);
                allowed.Add(ActivityType.RepairOrderCreatedFromInspection);
                allowed.Add(ActivityType.CustomerApprovedRepairEstimate);
                allowed.Add(ActivityType.TechnicianStartedRepairWork);
                allowed.Add(ActivityType.RepairCompleted);
            }

            if (HasOwnAccess)
            {
                // Assigned work only; records are scoped to the mechanic's orders.
                allowed.Add(ActivityType.RepairOrderCreatedFromInspection);
                allowed.Add(ActivityType.CustomerApprovedRepairEstimate);
                allowed.Add(ActivityType.TechnicianStartedRepairWork);
                allowed.Add(ActivityType.RepairCompleted);
            }

            if (HasFinancialAccess)
            {
                // Financial, invoice, payroll, and purchasing activity.
                allowed.Add(ActivityType.CustomerInvoicePaidInFull);
                allowed.Add(ActivityType.PartsPurchaseReceivedIntoStock);
                allowed.Add(ActivityType.EmployeePayrollPaymentRecorded);
            }

            return allowed;
        }

        public async Task<RevenueChartDTO> GetRevenueChartAsync(SummaryStatisticsRequestDTO request)
        {
            if (!HasAnyDashboardScope)
                throw new ForbiddenAccessException();

            if (!CanViewFinancial)
                return new RevenueChartDTO();

            var range = await ResolveRangeAsync(request);
            var payments = await _repository.GetRevenueChartDataAsync(range);
            var items = new List<RevenueChartItemDTO>();

            if (request.Type == DashboardDateTimeType.ThisYear)
            {
                var year = range.LocalStartDate.Year;
                var revenueByMonth = new decimal[12];

                foreach (var payment in payments)
                {
                    var localDate = await _generalSettingsService.ConvertUtcToLocalTimeAsync(payment.PaymentDate);
                    if (localDate.Year == year)
                        revenueByMonth[localDate.Month - 1] += payment.Amount;
                }

                for (var month = 1; month <= 12; month++)
                {
                    items.Add(new RevenueChartItemDTO
                    {
                        Date = new DateTime(year, month, 1),
                        Revenue = revenueByMonth[month - 1]
                    });
                }
            }
            else
            {
                var revenueByDate = new Dictionary<DateOnly, decimal>();

                foreach (var payment in payments)
                {
                    var localDate = await _generalSettingsService.ConvertUtcToLocalTimeAsync(payment.PaymentDate);
                    var date = DateOnly.FromDateTime(localDate);
                    if (date >= range.LocalStartDate && date < range.LocalEndDate)
                    {
                        revenueByDate.TryGetValue(date, out var current);
                        revenueByDate[date] = current + payment.Amount;
                    }
                }

                for (var date = range.LocalStartDate; date < range.LocalEndDate; date = date.AddDays(1))
                {
                    revenueByDate.TryGetValue(date, out var revenue);
                    items.Add(new RevenueChartItemDTO
                    {
                        Date = date.ToDateTime(TimeOnly.MinValue),
                        Revenue = revenue
                    });
                }
            }

            return new RevenueChartDTO
            {
                Items = items,
                StartDate = range.LocalStartDate,
                EndDate = range.LocalEndDate == DateOnly.MaxValue
                    ? DateOnly.MaxValue
                    : range.LocalEndDate.AddDays(-1)
            };
        }

        private async Task<DashboardDateRange> ResolveRangeAsync(SummaryStatisticsRequestDTO request)
        {
            var localToday = (await _generalSettingsService.ConvertUtcToLocalTimeAsync(DateTime.UtcNow)).Date;
            var settings = await _generalSettingsService.GetGeneralSettingsAsync();
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(settings.TimeZoneId);

            DateTime localStart;
            DateTime localEnd;

            switch (request.Type)
            {
                case DashboardDateTimeType.Today:
                    localStart = localToday;
                    localEnd = localToday.AddDays(1);
                    break;
                case DashboardDateTimeType.ThisWeek:
                    var weekStart = localToday.AddDays(-(((int)localToday.DayOfWeek + 6) % 7));
                    localStart = weekStart;
                    localEnd = weekStart.AddDays(7);
                    break;
                case DashboardDateTimeType.ThisMonth:
                    localStart = new DateTime(localToday.Year, localToday.Month, 1);
                    localEnd = localStart.AddMonths(1);
                    break;
                case DashboardDateTimeType.ThisYear:
                    localStart = new DateTime(localToday.Year, 1, 1);
                    localEnd = localStart.AddYears(1);
                    break;
                case DashboardDateTimeType.Custom:
                    var start = request.StartDate ?? DateTime.MinValue;
                    var end = request.EndDate ?? DateTime.MaxValue;
                    localStart = start == DateTime.MinValue || start == DateTime.MaxValue
                        ? start
                        : DateTime.SpecifyKind(start, DateTimeKind.Unspecified);
                    localEnd = end == DateTime.MinValue || end == DateTime.MaxValue
                        ? end
                        : DateTime.SpecifyKind(end, DateTimeKind.Unspecified);
                    break;
                default:
                    localStart = DateTime.MinValue;
                    localEnd = DateTime.MaxValue;
                    break;
            }

            var utcStart = ToUtcBoundary(localStart, timeZone);
            var utcEnd = ToUtcBoundary(localEnd, timeZone);
            var localStartDate = localStart == DateTime.MinValue
                ? DateOnly.MinValue
                : DateOnly.FromDateTime(localStart);
            var localEndDate = localEnd == DateTime.MaxValue
                ? DateOnly.MaxValue
                : DateOnly.FromDateTime(localEnd);

            return new DashboardDateRange(utcStart, utcEnd, localStartDate, localEndDate);
        }

        private static DateTime ToUtcBoundary(DateTime localValue, TimeZoneInfo timeZone)
        {
            if (localValue == DateTime.MinValue) return DateTime.MinValue;
            if (localValue == DateTime.MaxValue) return DateTime.MaxValue;

            var unspecified = DateTime.SpecifyKind(localValue, DateTimeKind.Unspecified);
            return TimeZoneInfo.ConvertTimeToUtc(unspecified, timeZone);
        }
    }
}
