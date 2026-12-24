namespace BusinessLayer.DTOs.CheckIns;

public class CheckInStatsDTO
{
    public int TotalCheckIns { get; set; }
    public int TodayCheckIns { get; set; }
    public int AwaitingCheckIns { get; set; }
    public int CompletedToday { get; set; }
}