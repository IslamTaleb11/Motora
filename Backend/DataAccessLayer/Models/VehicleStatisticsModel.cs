using System;

namespace DataAccessLayer.Models;

public class VehicleStatisticsModel
{
    public int TotalRepairs { get; set; }
    public int TotalVisits { get; set; }
    public decimal TotalSpent { get; set; }
    public DateTime? LastService { get; set; }
    public int CurrentMileage { get; set; }
}