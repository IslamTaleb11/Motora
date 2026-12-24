namespace Shared.Enums;

public enum RepairOrderResponse
{
    Success = 0,
    VehicleInspectionNotFound = 1,
    VehicleInspectionNotCompleted = 2,
    RepairOrderAlreadyExists = 3,
    PartNotFound = 4,
    PartQuantityNotAvailable = 5,
    ServiceNotFound = 6,
    DuplicatePart = 7,
    DuplicateService = 8,
    EmptyItems = 9,
    InvalidItem = 10,
    Failed = 11,
    RepairOrderNotFound = 12,
    RepairOrderStatusNotEditable = 13,
    VehicleInspectionMismatch = 14,
    InvalidRepairOrderStatus = 15,
    RepairOrderStatusUpdateConflict = 16,
    RepairOrderNotAccepted = 17,
    RepairOrderServiceNotFound = 18,
    RepairOrderServiceDoesNotBelongToOrder = 19,
    DuplicateRepairOrderService = 20,
    EmployeeNotFound = 21,
    EmployeeInactive = 22,
    EmployeeCompensationNotConfigured = 23,
    DuplicateEmployeeAssignment = 24,
    InvalidAllocatedHours = 25,
    AllocatedHoursExceedStandardLaborHours = 26,
    ServiceEmployeeAssignmentAlreadyExists = 27,
    VehicleRepairCompleted = 28
}
