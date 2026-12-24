namespace Shared.Enums;

public enum PartsPurchaseResponse
{
    Success = 0,
    InvalidRequest = 1,
    SupplierNotFound = 2,
    CategoryOrBrandNotFound = 3,
    DuplicateSku = 4,
    TotalMismatch = 5,
    Failed = 6,
    PartNotFound = 7
}
