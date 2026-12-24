namespace Shared.Enums;

public enum RepairOrderAmendmentReason : byte
{
    AdditionalDamageDiscovered = 1,
    AdditionalRepairRequired = 2,
    IncorrectInitialDiagnosis = 3,
    CustomerRequestedAdditionalWork = 4,
    Other = 5
}
