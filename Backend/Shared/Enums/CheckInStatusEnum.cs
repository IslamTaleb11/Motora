namespace Shared.Enums
{
    public class CheckInStatusEnum
    {
        public enum enStatus : byte
        {
            Awaiting = 0,
            InProgress = 1,
            Cancelled = 2,
            Completed = 3
        }
    }
}