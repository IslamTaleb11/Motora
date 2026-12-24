using Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Customers;

public class CustomerComplaintListDTO
{
    // Optional filter: All (0), Active (1), Inactive (2)
    public CustomerFilterEnum.CustomerFilter? Filter { get; set; } = CustomerFilterEnum.CustomerFilter.All;

    [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than 0")]
    public int Page { get; set; } = 1;

    [Range(1, 200, ErrorMessage = "PageSize must be between 1 and 200")]
    public int PageSize { get; set; } = 20;
}
