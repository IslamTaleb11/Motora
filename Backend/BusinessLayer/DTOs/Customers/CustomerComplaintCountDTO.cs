using Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Customers;

public class CustomerComplaintCountDTO
{
    public string? SearchTerm { get; set; }

    // Optional filter: All (0), Active (1), Inactive (2)
    public CustomerFilterEnum.CustomerFilter? Filter { get; set; } = CustomerFilterEnum.CustomerFilter.All;
}
