namespace Shared.Enums;

public enum RepairOrderServiceEmployeeWorkSessionsResponse
{
    Success,
    Failed,
    RepairOrderServiceEmployeeNotFound,
    RepairOrderServiceEmployeeCompleted,
    CantStartNewWorkSessionWhileAnotherIsInProgress,
    VehicleRepairCompleted
}
