namespace DataAccessLayer.Models;

public class CustomerListItemModel
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int VehiclesCount { get; set; }
    public DateTime? LastVisit { get; set; }
}
