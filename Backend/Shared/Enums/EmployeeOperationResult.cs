namespace Shared.Enums;

public enum EmployeeOperationResult
{
    Success,
    NotFound,
    UserNotFound,
    UserPersonNotFound,
    AlreadyEmployee,
    CompensationAlreadyExists,
    RoleNotFound,
    InvalidCompensation,
    ConcurrencyConflict,
    Failed
}
