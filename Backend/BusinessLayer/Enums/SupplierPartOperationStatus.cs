namespace BusinessLayer.Enums;

public enum SupplierPartOperationStatus
{
    Success,
    AlreadyLinked,
    NotFound,
    InvalidReference,
    DuplicateSku,
    DuplicateBarcode,
    Conflict,
    AlreadyInactive,
    AlreadyActive
}
