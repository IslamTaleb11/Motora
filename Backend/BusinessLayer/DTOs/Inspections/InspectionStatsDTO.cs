namespace BusinessLayer.DTOs.Inspections;

/// <summary>
/// Global dashboard statistics for the Vehicle Inspections management page.
/// </summary>
public class InspectionStatsDTO
{
    public int TotalInspections { get; set; }
    public int TodayInspections { get; set; }
    public int AwaitingInspections { get; set; }
    public int InProgressInspections { get; set; }
}
