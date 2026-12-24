namespace BusinessLayer.DTOs.Users;

public sealed class UserPagedResponseDTO
{
    public IReadOnlyCollection<UserListDTO> Items { get; init; } = Array.Empty<UserListDTO>();
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
