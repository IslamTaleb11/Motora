namespace BusinessLayer.DTOs.Common;

/// <summary>
/// Generic paginated response DTO used across business layer APIs.
/// </summary>
public class PagedResponseDTO<T>
{
    public List<T> Data { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize == 0
        ? 0
        : (int)Math.Ceiling((double)TotalCount / PageSize);
}
