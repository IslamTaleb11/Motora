using BusinessLayer.DTOs.Common;

namespace BusinessLayer.DTOs.Dashboard;

/// <summary>
/// Dashboard data scoped to the authenticated mechanic. Contains no financial,
/// payroll, inventory or other-employee information.
/// </summary>
public sealed class MechanicDashboardDTO
{
    public string MechanicName { get; set; } = string.Empty;
    public MechanicDashboardSummaryDTO Summary { get; set; } = new();
    public MechanicWorkSessionDTO? ActiveWorkSession { get; set; }
    public MechanicPerformanceDTO Performance { get; set; } = new();
    public List<MechanicRecentActivityDTO> RecentActivities { get; set; } = new();
}

public sealed class MechanicDashboardSummaryDTO
{
    public int AssignedRepairOrders { get; set; }
    public int InProgress { get; set; }
    public int CompletedToday { get; set; }
    public long WorkingTimeTodaySeconds { get; set; }
}

public sealed class MechanicWorkSessionDTO
{
    public int RepairOrderServiceEmployeeId { get; set; }
    public int RepairOrderId { get; set; }
    public string RepairOrderNumber { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string VehicleMake { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public long ElapsedSeconds { get; set; }
    public string WorkStatus { get; set; } = string.Empty;
}

public sealed class MechanicPerformanceDTO
{
    public int TotalCompletedRepairs { get; set; }
    public long TotalWorkingSeconds { get; set; }
    public int ActiveAssignments { get; set; }
}

public sealed class MechanicRecentActivityDTO
{
    public string ActivityType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RepairOrderNumber { get; set; } = string.Empty;
    public int? RepairOrderId { get; set; }
    public DateTime OccurredAt { get; set; }
}

public sealed class MechanicAssignmentsQueryDTO : PagedRequestDTO
{
    // All, Awaiting, InProgress, Completed
    public string? StatusGroup { get; set; }
}

public sealed class MechanicAssignmentDTO
{
    public int RepairOrderServiceEmployeeId { get; set; }
    public int RepairOrderId { get; set; }
    public string RepairOrderNumber { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string VehicleMake { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public DateTime? AssignedAt { get; set; }
    public string WorkStatus { get; set; } = string.Empty;
    public bool CanStartWorkSession { get; set; }
}

public sealed class MechanicActiveRepairOrderDTO
{
    public int RepairOrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string VehicleMake { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public List<MechanicActiveRepairOrderServiceDTO> AssignedServices { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public DateTime DateAssigned { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class MechanicActiveRepairOrderServiceDTO
{
    public string ServiceName { get; set; } = string.Empty;
}
