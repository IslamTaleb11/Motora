namespace DataAccessLayer.Models;

public sealed record DashboardDateRange(
    DateTime UtcStart,
    DateTime UtcEnd,
    DateOnly LocalStartDate,
    DateOnly LocalEndDate);
