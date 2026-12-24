namespace BusinessLayer.DTOs.StockMovements;

public class StockMovementPagedResponseDTO
{
    public List<StockMovementListDTO> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
