namespace Shared.Enums
{
    public class VehicleUpdateResponseEnum
    {
        public enum enResponse
        {
            Success = 0,
            NotFound = 1,
            ExistingPlate = 2,
            DatabaseError = 3,
            Conflict = 4
        }
    }
}
