namespace DataAccessLayer.Models;

public sealed class InspectionItemListModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
