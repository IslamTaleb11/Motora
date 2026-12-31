using System;
using System.Collections.Generic;

namespace DataAccessLayer.Models;

public sealed class MechanicDashboardSummaryModel
{
    public int AssignedRepairOrders { get; set; }
    public int InProgress { get; set; }
    public int CompletedToday { get; set; }
    public long WorkingTimeTodaySeconds { get; set; }
}

public sealed class MechanicWorkSessionModel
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

public sealed class MechanicPerformanceModel
{
    public int TotalCompletedRepairs { get; set; }
    public long TotalWorkingSeconds { get; set; }
    public int ActiveAssignments { get; set; }
}

public sealed class MechanicRecentActivityModel
{
    public string ActivityType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RepairOrderNumber { get; set; } = string.Empty;
    public int? RepairOrderId { get; set; }
    public DateTime OccurredAt { get; set; }
}

public sealed class MechanicAssignmentModel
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

/// <summary>
/// One active repair order owned by the authenticated mechanic, with the
/// services assigned to that mechanic on the order.
/// </summary>
public sealed class MechanicActiveRepairOrderModel
{
    public int RepairOrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string VehicleMake { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public List<MechanicActiveRepairOrderServiceModel> AssignedServices { get; set; } = new();
    public byte RepairOrderStatus { get; set; }
    public DateTime DateAssigned { get; set; }
}

public sealed class MechanicActiveRepairOrderServiceModel
{
    public string ServiceName { get; set; } = string.Empty;
}
