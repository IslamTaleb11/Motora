namespace DataAccessLayer.Models;

public class RepairOrderFilter
{
    public int? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? MechanicId { get; set; }
    public int? CustomerId { get; set; }
    public int? AssignedEmployeeId { get; set; }
    public string? SearchTerm { get; set; }
}
