namespace Shared.Enums;

public enum RepairOrderServiceEmployeeAdditionalHourReason : byte
{
    UnexpectedTechnicalIssue = 1,
    ComplexRepair = 2,
    AdditionalWorkRequired = 3,
    IncorrectInitialDiagnosis = 4,
    DifficultVehicleCondition = 5,
    PartsRelatedDelay = 6,
    ReworkRequired = 7,
    Other = 8
}
