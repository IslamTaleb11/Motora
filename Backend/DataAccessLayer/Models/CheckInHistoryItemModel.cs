using System;

namespace DataAccessLayer.Models;

public class CheckInHistoryItemModel
{
    public int CheckInId { get; set; }
    public DateTime CheckInDate { get; set; }
    public string? MechanicName { get; set; }
    public string? Notes { get; set; }
}