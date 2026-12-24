namespace DataAccessLayer.Models;

public class CompanyItemModel
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
}

public class ModelItemModel
{
    public int Id { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public int TypeId { get; set; }
    public string typeName { get; set; } = string.Empty;
}

public class FuelTypeItemModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class VehicleTypeItemModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
