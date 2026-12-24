namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// A customer associated with a specific vehicle.
/// </summary>
public class VehicleCustomerDTO
{
    public int CustomerId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
}
