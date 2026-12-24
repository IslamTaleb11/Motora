namespace Shared.Enums
{
    /// <summary>
    /// Inspection workflow status.
    /// The VehicleInspections table has no status column of its own; the status is
    /// exposed by the related VehicleCheckIn record, whose numeric values are kept
    /// aligned with this enum.
    /// </summary>
    public class InspectionStatusEnum
    {
        public enum enStatus : int
        {
            Pending = 1,
            InProgress = 2,
            Cancelled = 3,
            Completed = 4
        }
    }
}
