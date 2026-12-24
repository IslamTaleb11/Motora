namespace Shared.Enums;

public enum RepairOrderServiceEmployeeAdditionalHoursResponse
{
    Success = 0,
    Failed = 1,
    RepairOrderServiceEmployeeNotFound = 2,
    FailedToCreate = 3,
    AllocatedStandardLaborHoursExceeded = 4,
    RequestedAdditionalHoursExceedActualExcessHours = 5,
    AdditionalHoursRequestNotFound = 6,
    ApprovedHoursRequiredForPartialApproval = 7,
    ApprovedHoursMustBeLessThanRequestedHours = 8,
    VehicleRepairCompleted = 9,
}
