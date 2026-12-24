namespace Shared.Enums;

public enum VehicleRepairResponse
{
    Success,
    Failed,
    VehicleRepairNotFound,
    VehicleRepairAlreadyExists,
    RepairOrderNotFound,
    InvalidStatus,
    RepairOrderCancelled,
    ActiveWorkSessionsExist,
    PendingAdditionalHoursExist,
    ActiveStockReservationsExist,
    VehicleRepairNotFoundOrInProgress
}
