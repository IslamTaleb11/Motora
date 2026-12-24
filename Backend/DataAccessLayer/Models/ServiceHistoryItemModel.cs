using System;

namespace DataAccessLayer.Models;

public class ServiceHistoryItemModel
{
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime InspectedAt { get; set; }
    public decimal TotalCost { get; set; }
    public string Status { get; set; } = string.Empty;
}
