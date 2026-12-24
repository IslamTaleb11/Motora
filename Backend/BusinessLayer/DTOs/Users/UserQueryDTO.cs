using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Users;

public sealed class UserQueryDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be greater than zero.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 20;

    [StringLength(255, ErrorMessage = "Search must be at most 255 characters.")]
    public string? Search { get; set; }
}
