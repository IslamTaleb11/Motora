using System;

namespace DataAccessLayer.Models;

public class ActivityItemModel
{
    public string ActivityType { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Description { get; set; } = string.Empty;
}